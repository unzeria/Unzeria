using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

public static class UnzeriaLocal {
 static byte[] page;
 static void Send(Stream s,string code,string type,byte[] content){
  var headers=Encoding.ASCII.GetBytes("HTTP/1.1 "+code+"\r\nContent-Type: "+type+"; charset=utf-8\r\nCache-Control: no-store\r\nX-Content-Type-Options: nosniff\r\nX-Frame-Options: DENY\r\nConnection: close\r\nContent-Length: "+content.Length+"\r\n\r\n");
  s.Write(headers,0,headers.Length);s.Write(content,0,content.Length);
 }
 static void Serve(object state){
  using(var client=(TcpClient)state)try{
   client.ReceiveTimeout=4000;client.SendTimeout=8000;
   var stream=client.GetStream();
   var reader=new StreamReader(stream,Encoding.ASCII);
   string[] request=(reader.ReadLine()??"").Split(' ');
   if(request.Length!=3||request[0]!="GET")return;
   string path=request[1],line;bool host=false;
   for(int i=0;i<80;i++){
    line=reader.ReadLine(); if(line=="")break;
    if(line==null||i==79)return;
    if(line.Equals("Host: 127.0.0.1:4297",StringComparison.OrdinalIgnoreCase))host=true;
    if(line.Equals("Sec-Fetch-Site: cross-site",StringComparison.OrdinalIgnoreCase))return;
   }
   if(!host)return;
   if(path=="/"){Send(stream,"200 OK","text/html",page);return;}
   bool tech=path=="/tech-index"; bool binance=Regex.IsMatch(path,@"^/binance/(fapi/v1/klines|futures/data/openInterestHist)\?symbol=[A-Z0-9]{3,24}&(interval|period)=(5m|1h|4h|1d|1w)&limit=(30|100|760)$");
   if(!tech&&!binance&&!Regex.IsMatch(path,@"^/market/(tickers|kline|depth|funding_rate)\?[A-Za-z0-9=,&_]{1,512}$")){
    Send(stream,"404 Not Found","text/plain",new byte[0]);return;
   }
   try{
    var req=(HttpWebRequest)WebRequest.Create(tech?"https://singularity-index.org/":binance?"https://fapi.binance.com/"+path.Substring(9):"https://fapi.bitunix.com/api/v1/futures"+path);
    Uri proxy; if(Uri.TryCreate(Environment.GetEnvironmentVariable("HTTPS_PROXY"),UriKind.Absolute,out proxy) && proxy.Scheme=="http") req.Proxy=new WebProxy(proxy);
    req.Timeout=12000;req.ReadWriteTimeout=8500;req.AllowAutoRedirect=false;
    req.AutomaticDecompression=DecompressionMethods.GZip|DecompressionMethods.Deflate;
    req.UserAgent="UNZERIA/1.0";req.Accept="application/json";
    using(var response=req.GetResponse())
    using(var buf=new MemoryStream()){
     response.GetResponseStream().CopyTo(buf);
     Send(stream,"200 OK",tech?"text/plain":"application/json",buf.ToArray());
    }
   }catch(Exception e){
    Console.WriteLine((binance?"Binance ":"Bitunix ")+path.Split('?')[0]+" - "+e.Message);
    Send(stream,"502 Bad Gateway","application/json",Encoding.ASCII.GetBytes("{\"code\":502}"));
   }
  }catch(Exception e){Console.WriteLine(e.Message);}
 }
 public static void Run(string file){
  page=File.ReadAllBytes(file);
  ServicePointManager.DefaultConnectionLimit=12;
  ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
  var server=new TcpListener(IPAddress.Loopback,4297);
  server.Start();
  Console.WriteLine("http://127.0.0.1:4297/  |  Beenden mit Strg+C");
  if(Environment.GetEnvironmentVariable("UZ_CHECK")!="1")Process.Start(new ProcessStartInfo("http://127.0.0.1:4297/"){UseShellExecute=true});
  try{while(true)ThreadPool.QueueUserWorkItem(Serve,server.AcceptTcpClient());}
  finally{server.Stop();}
 }
}
