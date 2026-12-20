# UNZERIA · 20.12.2026

## Eingebaut · 20.12.2026 · OpenTick

Dieser Stand ersetzt die älteren Prüfnotizen unten. GUSS & Risiko zeigt die konfigurierbaren Prüfungen 4/5, 19/20 und 27. Die Fusion-Modelle 0,618 und 0,882 bleiben separat. Die Vorwarnung gilt nur für den aktiven Chart bei Kerzenschluss. Der Rechner teilt ein selbst gewähltes USDT-Budget durch den ATR-Abstand. Keine automatische Position oder Ausstiegsregel.

Eigene Modellentscheidungen sind der Schlussvergleich mit früheren Schlüssen, Wilder-ATR, höchstens 15 Rücklaufkerzen und Fib-Nähe bis 0,25 ATR als Hinweis. Bei SFP gilt das 10er-Extrem mit fünf schwächeren Vorgängern und mindestens zwei bestätigenden Folgekerzen. Für Nr. 27 gilt die ursprüngliche 20er-Grenze bis zehn Kerzen nach dem Ausbruch. Bestätigung erst bei späterem Schluss jenseits der Testkerze in Ausbruchsrichtung. Volumen dient als Kontext.

## Hsaka, EmperorBTC und CryptoCred · 20.12.2026

| Quelle | Zuordnung im Projekt | Prüfvorschlag ohne zusätzliche Stimme |
|---|---|---|
| [Hsaka, Abschnitt 3](https://de.slideshare.net/slideshow/hsakatradespdf/251563447#2) | Nr. 19/20, Sweep und Stop Hunt | Swing Failure Pattern als Zusatzmerkmal. Vorher markantes Swing-Hoch überschritten und dieselbe Kerze darunter geschlossen, am Tief umgekehrt. Ein beliebiges 10er-Extrem allein belegt die Relevanz nicht. Für die Auswahl markanter Swings fehlt ein numerischer Grenzwert. |
| [EmperorBTC, Confirmation and Retest](https://de.scribd.com/document/503955653/EmperorBTC-Trading-Manual-final) | Nr. 27, Breakout-Retest | Ausbruch, Rücktest am ursprünglichen Niveau und anschließende Fortsetzung getrennt anzeigen. Kontakt allein belegt keine Fortsetzung. Volumen im jeweiligen Modell separat ausweisen. Ein Fusion-Fib-Kontakt kann auf einem anderen Niveau liegen. |
| [CryptoCred und DonAlt, Kapitelübersicht](https://x.com/CryptoCred/status/2086006272373956872) | Risikokontext außerhalb der Wertung | 35:00 Positionsgröße abhängig von Volatilität, 45:04 zu frühes Schließen von Gewinnern. Nur Beitrag und Kapitelmarken geprüft. Keine belastbare Formel oder Ausstiegsregel daraus abgeleitet. |

Prüffälle für die nächste Änderung. Ein Docht mit Schluss zurück am selben Swing und ein Ausbruch mit Schluss außerhalb und Rückkehr in der Folgekerze (Nr. 28) haben unterschiedliche Zeitabläufe. Bei Nr. 27 einen bloßen Kontakt, eine Fortsetzung und ein Scheitern separat testen. Die 41 Gruppen und Live-Signale bleiben unverändert.

## GUSS 6.6 · Videoabgleich vom 20.12.2026

Die [Einstellungen mit Zeitmarken](GUSS-6.6-Einstellungen.md) ergänzen den Transkriptabgleich. Im Bild stehen die drei Mindestabstände zunächst jeweils auf 0,5 ATR bei Länge 14. Eine Gegenkerze in Folge mit maximal 0,1 ATR Körper ist erlaubt. Die Vorwarn-EMAs für 21, 50 und 200 sind 14, 35 und 170. Später wird der Abstand 50/200 auf 0 gesetzt. Die Signalberechnung bleibt unverändert.

## Nachtrag zum GUSS-Indikator 6.6 · Nutzertranskript · 20.12.2026

Stand der Quellen für Nr. 4 und 5. Die folgenden Punkte ergänzen den PDF-Abgleich. Sie ändern die laufende Berechnung noch nicht. Version 6.7 wird im Video nur angekündigt.

| Zeit | Aussage des Videos | Abweichung oder offene Frage |
|---|---|---|
| 02:23 und 03:43–05:13 | GUSS beginnt am neuen Hoch, Reverse-GUSS am neuen Tief mit anschließender Erholung. Ein Docht allein genügt beim Hoch nicht. Lookback 20, alternativ 25–30. | Die Grundrichtung von Nr. 5 ist bestätigt. Die vollständige Spiegelung aller Filter und Ausstiege ist offen. Der Code prüft Hoch und Tief einschließlich Docht. Ob der Schluss gegen frühere Schlüsse oder frühere Dochte verglichen wird, ist im Text nicht eindeutig. |
| 05:13–05:44 | Bestätigung 0 erlaubt die erste Rücklaufkerze, 1 verlangt mindestens zwei Kerzen. | Die aktuelle Mindestzahl ist nicht einstellbar. |
| 05:44–09:03 | EMA-Reihenfolge und Abstände separat filtern. ATR-Länge 14. Abstände zwischen 21/50, 50/200 sowie Preis/21. EMA 200 im Trendfilter optional. | 1,5 ATR wird für 21/50 diskutiert. Keine vollständige Liste verbindlicher Standardwerte. Der Code nutzt mittlere Kerzenspanne und Mindestkörper statt dieser Filter. |
| 09:03–09:55 | Einstiegs-EMA 21, 50 oder 200. Sprecher bevorzugt 50 und 200. | Nr. 4 und 5 prüfen nur EMA 50. Ein ausgeschalteter Trendfilter für 200 schaltet den Einstieg an 200 nicht automatisch aus. |
| 09:55–12:39 | Kleine Gegenkerzen sind optional begrenzbar. Start und erster EMA-Kontakt sind getrennt. Kontakt bleibt als Ereignis sichtbar. | Einheit der Körpergrenzen 0,1 und 0,05 unklar. Der Scanner verwirft auch Kontakte bei Schluss jenseits der EMA. Spätere Invalidierung und frühere Berührung getrennt halten. |
| 12:39–17:08 | Vorwarnung für EMA 50 beispielsweise an EMA 35. Alarme unabhängig von der Linienanzeige, mit auswählbaren Zeitrahmen. | Weitere Vorwarnperioden im Transkript nicht eindeutig. 6m vorhanden, 12m und 24m fehlen. Schlusskurse allein erlauben keine zuverlässige Vorwarnung innerhalb einer Kerze. |

Die PDF erläutert zusätzlich Fibonacci, das erste Ziel und das Stoppmanagement für Long an EMA 50. Diese Regeln sind für die übrigen Einstiegs-EMAs und Reverse-GUSS im Transkript nicht belegt.

## Quellenabgleich vom 20.12.2026 · noch keine Änderung an den Signalen

- Kryptomano, GUSS Sniperentry Strategie (1).pdf, August 2025, S. 3–4 und 8–15 · GUSS Long. Impulsives höheres Hoch mit deutlichem Abstand zur EMA 21, dann direkter Rücklauf zur EMA 50. Eine bullische Zwischenkerze vor der ersten Berührung invalidiert den Kandidaten auf diesem Zeitrahmen. Höhere Zeitrahmen separat prüfen. EMA 200 wird als Werkzeug genannt, ohne verbindlichen Richtungsfilter.
- S. 10–11 · 0,5 / 0,559 / 0,618 / 0,667 / 0,786 als zusätzliche Bestätigung. Basistreffer und Fib-Überschneidung getrennt ausweisen. Keine feste Toleranz angegeben. Aus abgeschlossenen Kerzen lässt sich die genaue Intrabar-Reihenfolge nicht immer ableiten.
- S. 12 und 15 · Erstes Ziel ist die EMA 21. 25 % Teilgewinn und Stopp unter dem letzten Tief sind Beispiele. Beim Erreichen der EMA 21 oberhalb des Einstiegs wird Break-even beschrieben. Kein festes zweites Ziel. Keine R-GUSS-Regel im Text.
- Codeabweichungen · Mindestabstand einer mittleren Spanne, Kerzenkörper ab 60 % der mittleren Spanne und Schlussfilter an der EMA 50 bleiben eigene Annahmen. Nr. 4 hat noch keine eigene Ziel-/Stopp-Verfolgung. Nr. 5 ist durch das spätere Transkript in der Grundrichtung bestätigt. Fusion 0,618 und 0,882 bleibt separat.

- Bootcamp(1).txt, Tag 7 · LSOB. Nach Überschreiten eines Hochs oder Tiefs kann eine Reaktionskerze genügen. Die gesamte Extremkerze bildet den Block. Erst nach Verlassen folgt ein Retest mit Berührung und passendem Ablehnungsdocht. Die zulässige Eindringtiefe beim Schluss ist Ermessenssache. Zwei Folgekerzen und 30 % sind UNZERIA-Parameter. Der Text belegt keine eigenständige Versionsbezeichnung 3.0.
- Bootcamp(1).txt, Tag 6 · Inducement. Überschreiten eines Referenzextrems und Rückschluss in die Spanne. Der zusätzliche EMA-Filter und die 5/20-Fenster in Nr. 18 sind Modellannahmen. Nr. 19 prüft bereits einen Rückschluss über zehn Kerzen. Bei identischen Referenzpunkten keine doppelte Bestätigung ableiten.
- Chento(1).txt, Abschnitt 01 · Dwell. Maßgeblich ist die historische Aufenthaltsdauer im Preisbereich. Die aktuelle Überlappung von vier Kerzen mit anschließendem Ausbruch misst diese Dauer nicht. Preisraster, Rückblick und die Schätzung der Aufenthaltsdauer aus Kerzen müssen gesondert festgelegt werden.
- ICT(1).txt · First Presented FVG und Inversion. Das erste FVG eines definierten Zeitfensters ist eine andere Auswahl als das letzte FVG. Regeln aus NQ-Beispielen vor einer Übertragung auf BTC separat mit Sitzung und Zeitzone definieren.

## KI & Tech und BTC-Marken

Der Monitor enthält sieben Zeitreihen von https://singularity-index.org/ mit bis zu 24 abgeschlossenen Perioden. Aktualisieren lädt den öffentlichen Datenstand über Start.cmd für die aktuelle Sitzung. Die Reihen haben unterschiedliche Veröffentlichungszeitpunkte. Veränderungen bei Prozentwerten stehen in Prozentpunkten.

Die 13 persönlichen BTC-Marken und drei geschätzten Hyblock-Bänder stammen vom 20.12.2026. Nur sichtbare Grenzen erscheinen in der OpenTick-Level-Spalte, sofern Platz vorhanden ist. Die vollständige Liste steht unter BTC-Marken. Beide Bereiche sind unabhängig von der Fusion-Berechnung.

## Korrektur der Rücklaufberechnung

Ab der ersten abgeschlossenen Folgekerze beendet ein Ziel vor Einstieg das Modell ohne Ergebnis. Der Fall kann später nicht erneut einsteigen. Berührt eine Kerze beide Marken, zählt bei unklarer Reihenfolge weder Gewinn noch Verlust. Eröffnet sie bereits am Ziel oder jenseits davon, gilt das Ziel als zuerst erreicht. Das bestehende Fenster von 20 Folgekerzen gilt einschließlich Kerze 20. Der historische Vergleich weist verfallene Fälle und Ziele vor Einstieg separat unter „Ohne Einstieg“ aus. Frühere Vergleichswerte können sich dadurch ändern.

## Fusion und Scanner

Die Richtung eines offenen Rücklaufmodells wird mit „wartet“ oder „berührt“ angezeigt. Eine Berührung ist keine Ausführungsbestätigung. Der Scanner zeigt die Verteilung vor dem Filtern und kennzeichnet Gegenrichtungen. Die Einzelprüfungen in Fusion ändern weder Einstieg noch historischen Vergleich.

Dwell ist eine eigene Näherung aus der gemeinsamen Preisspanne von vier Kerzen und einem anschließenden Ausbruch. Sie zeigt die jüngste passende Zone. Die Liquidationsansicht zeigt erfasste Binance-Meldungen nach Minute und Preis, keine zukünftigen Ziele.

## Daten pausiert

Die Hauptliste zeigt je nach Verfügbarkeit 37 bis 41 Zeilen. Unter „Daten pausiert“ stehen die Gründe. Jede Prüfung kehrt automatisch zurück, sobald sie wieder auswertbar ist. Für die lokalen REST-Abfragen Start.cmd verwenden.

- 37 Buch-Imbalance prüft eine frische Momentaufnahme bis mindestens 1 % auf beiden Seiten der Buchmitte. Bitunix wird mit limit=max abgefragt. Für die Grenzwerte 55 und 45 % zählt der ungerundete Kaufanteil.
- 38 Liquidation Reversal braucht eine vollständig beobachtete 5-Minuten-Kerze und einen nachfolgenden Trade. Je nach Start dauert das rund 5 bis 10 Minuten plus Abrufzeit. Binance veröffentlicht Teilmeldungen. Eine lückenlose Liste aller Liquidationen ist damit nicht möglich.
- 39 OI-Divergenz vergleicht nur exakt gemeinsame Zeitpunkte im Abstand von 30 Minuten. Bei Verzögerung ist eine 5-Minuten-Kerze Rückstand erlaubt. Der Endzeitpunkt steht in der Zeile.
- 45 Großorders braucht mindestens 60 Sekunden Beobachtungszeit und 20 aggregierte Trades. Eine Pause von mehr als 15 Sekunden zwischen Trades startet die Beobachtung für 38 und 45 vorsichtshalber neu. Beim Zeitrahmenwechsel desselben Coins bleibt der Stream bestehen. Coinwechsel und Simulation trennen ihn.
- 41 Funding bleibt separat. Bitunix REST fundingRate wird als Dezimalanteil interpretiert und mit 100 multipliziert. Die Einheit des WS-Felds fr ist nicht unabhängig bestätigt. Ohne REST-Wert bleibt die Anzeige im Livebetrieb leer oder meldet fehlende Daten.

55 ursprüngliche Regeln bleiben im Quellcode. 47 davon ergeben 41 Anzeigen im Scanner und in der Fusion-Übersicht. Die ursprünglichen Nummern bleiben erhalten. Die zwei Fusion-Einstiegsmodelle und der historische Vergleich sind unverändert.

## Aus der Hauptbewertung genommen

- 21 Equal Highs / Lows und 22 Premium / Discount bleiben als Kontext.
- 29 Support / Resistance erscheint als Chartmarken für die 20 vorangegangenen Kerzen in der OpenTick-Level-Spalte.
- 41 Funding bleibt als Marktdatum im Kopfbereich.
- 46 Elliott und 53 Harmonics stehen im Expertenbereich.
- 51 Doppeltop / -boden und 52 Schulter-Kopf-Schulter sind vorerst ausgeblendet. Die Berechnung bleibt für eine spätere Wiederaufnahme erhalten.

## Zusammengeführt

- 4 + 5 GUSS und R-GUSS
- 7 + 8 Golden Pocket und OTE
- 9 + 10 Orderblock Long und Short
- 16 + 17 CHoCH und Strukturwechsel
- 19 + 20 Liquidity Sweep und Stop Hunt
- 47 + 48 RSI- und MACD-Divergenz

Eine Gruppe zählt einmal. Gegensätzliche Richtungen heißen Konflikt. Einzelheiten bleiben aufklappbar. Die 41 Anzeigen sind keine unabhängigen Stimmen. Zur Wiederherstellung im Projekt die Einträge in groups.js anpassen und die angezeigte Anzahl im Build aktualisieren.
