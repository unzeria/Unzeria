# UNZERIA · GUSS und R-GUSS 6.6

Bildabgleich vom 20.12.2026 mit dem [Loom-Tutorial vom 22.10.2025](https://www.loom.com/share/c826b0732fa74b41967b838231c80597). Die Werte beschreiben die gezeigte Konfiguration. Der Anbieter kann andere Voreinstellungen verwenden. Version 6.7 wird nur angekündigt.

| Zeit im Video | Einstellung | Beobachtung |
|---|---|---|
| 02:05 | Lookback und Bestätigung | 20 Kerzen, 0 Bestätigungskerzen. Später wird auch 30 gezeigt. |
| 02:05 | Trendfilter | Aktiv, EMA 200 eingeschlossen. Separater Schalter zum Ausschließen der EMA 200. |
| 02:05 | Ziel-EMA → Vorwarn-EMA | 21 → 14, 50 → 35, 200 → 170. Alle drei Vorwarnlinien ausgeblendet. |
| 06:48 | ATR-Länge | 14. Beide Abstandsfilter aktiv. |
| 06:48 | Mindestabstände | EMA 21/50, EMA 50/200 und Preis/EMA 21 jeweils 0,5 ATR. Bei 10:16 steht EMA 50/200 auf 0. |
| 06:48 | Long und Short | EMA 50 und 200 aktiv, EMA 21 aus. Die Zielauswahl ist vom Trendfilter getrennt. |
| 06:48 und 10:16 | Gegenkerzen | Maximal eine in Folge, Körper höchstens 0,1 ATR. Die ebenfalls erwähnte 0,05 ist eine Variante. |
| 06:48 | Beschriftung | Abstand 0,5 ATR und zusätzlich 0,5 ATR für EMA 200. |
| 14:37 | Vorwarnalarme | Für EMA 50 und 200 aktiv, für EMA 21 aus. Sichtbarkeit der Linien unabhängig. |
| 14:37 | Alarmzeiträume aktiv | 3m, 5m, 15m, 30m, 1h, 2h, 4h, 1T |
| 14:37 | Alarmzeiträume abgewählt | 6m, 12m, 24m, 1W |
| 14:37 | ATR-Stopp | Anzeige aus. Felder zeigen Länge 14, RMA, Faktor 1,2 und Hoch/Tief. Daraus folgt keine aktive Stoppregel. |

## Abgleich mit UNZERIA Nr. 4 und 5 vor dem Umbau

- Ein bloßer Docht am neuen Hoch reicht laut Erklärung nicht. Der Scanner prüft bislang Extremwerte inklusive Docht. Offen bleibt, ob der neue Schluss frühere Schlüsse oder frühere Hochs bzw. Tiefs übertreffen muss.
- Die bisherige mittlere Spanne und die Mindestkörpergröße von 60 % bilden die drei ATR-Filter und die Gegenkerzentoleranz nicht ab. Die Glättung des separaten ATR-Stopps belegt keine Glättung der Abstandsfilter.
- Start, Vorwarnung und erste Berührung getrennt erfassen. Bei 0 Bestätigungskerzen darf bereits die erste Rücklaufkerze treffen, bei 1 frühestens die zweite. Der Scanner prüft bislang nur EMA 50 und zusätzlich die Schlussseite. Eine spätere Verletzung darf den historischen Kontakt nicht löschen.
- Das Video zeigt keine vollständige Regel für konkurrierende Kontakte, Ablauf des Setups oder sämtliche Short-Ausstiege. Die PDF-Regeln für Long an EMA 50 deshalb nicht automatisch übertragen.

Update vom 20.12.2026. Das neue Modell ist im Scanner eingebaut. Die Annahmen stehen oben in Setup-Verlauf.md. Die Fusion-Gewichtung bleibt unverändert.
