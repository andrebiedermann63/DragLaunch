# DragLaunch – Hilfe

Diese Hilfe öffnet sich in DragLaunch mit **F1** oder über das Hauptmenü → «Hilfe…». In einem Fenster (Einstellungen, Eigenschaften, Windows-Funktionen) zeigt F1 gleich das passende Kapitel.

## Erste Schritte {#start}

DragLaunch ist eine Startleiste mit Kacheln und Tabs. Auf jede Kachel kommt ein Programm, ein Ordner, eine Datei, eine Webseite oder eine Windows-Funktion. Ein Klick startet es.

- **Etwas hinzufügen:** Programm, Datei oder Ordner aus dem Explorer, dem Startmenü oder dem Browser auf eine Kachel ziehen.
- **Fertige Einträge:** Hauptmenü → «Windows-Funktion hinzufügen…» bietet Windows-Einstellungen, Werkzeuge, Ordner, Steam-Spiele, Store-Apps und eingebaute Helfer.
- **Hauptmenü:** der Menüknopf oben links (drei Striche) oder Rechtsklick auf eine leere Stelle.
- **Einblenden:** DragLaunch erscheint, wenn du die Maus kurz an den Bildschirmrand hältst (Standard: unten). Siehe «Einblenden am Bildschirmrand».
- **Wegschicken:** Taste **Esc** oder einfach in ein anderes Fenster klicken.

Fährst du mit der Maus über einen Menüeintrag oder eine Einstellung, erklärt ein kurzer Text, was er tut.

## Kacheln und Tabs {#tiles}

- **Starten:** Klick auf die Kachel. Läuft das Programm schon, holt der Klick sein Fenster nach vorne (auch wenn es minimiert ist), statt es nochmals zu starten. **Shift+Klick** startet immer neu. Das gilt für Programm-Kacheln ohne Argumente; Einstellung für alle Kacheln in den Einstellungen, pro Kachel per Rechtsklick → «Wenn das Programm schon läuft» oder in den Eigenschaften.
- **Verschieben:** Kachel auf einen anderen Platz ziehen. Ist er belegt, tauschen die beiden.
- **Duplizieren:** beim Ziehen **Shift** halten.
- **In einen anderen Tab:** Kachel über einem Tab kurz halten (der Tab wechselt) oder direkt auf dem Tab loslassen.
- **Mehrere auf einmal:** **Strg+Klick** wählt Kacheln aus, **Strg+A** alle im Tab. Ausgewählte Kacheln lassen sich gemeinsam ziehen, färben, starten, entfernen oder in einen anderen Tab verschieben (Rechtsklick). **Esc** hebt die Auswahl auf.
- **Pfad kopieren:** Rechtsklick → «Pfad kopieren» legt den vollständigen Pfad bzw. die Webadresse in die Zwischenablage.
- **Kachelfarbe:** Rechtsklick → «Kachelfarbe…», z. B. um Gruppen zu bilden.
- **Lücken schliessen:** Hauptmenü → «Icons zusammenrücken (Lücken schliessen)».
- **Spalten und Zeilen:** am rechten Fensterrand (Spalten) oder am oberen Rand (Zeilen) ziehen, oder in den Einstellungen.

**Tabs**
- Rechtsklick auf einen Tab: umbenennen, neuen Tab rechts davon, verschieben, Tabfarbe, löschen.
- Tabs lassen sich mit der Maus an eine andere Stelle ziehen.
- Welcher Tab nach dem Start erscheint, legst du in den Einstellungen fest.

## Ziehen und Ablegen {#dragdrop}

- **Hineinziehen:** aus Explorer, Startmenü, Desktop oder Browser. Die Kachel landet unter der Maus, sonst auf dem nächsten freien Platz.
- **Verknüpfungen** (.lnk, .url) werden aufgelöst: Die Kachel zeigt direkt auf das Ziel und funktioniert auch, wenn die Verknüpfung gelöscht wird.
- **Startmenü-Programme** werden mit ihrem echten Programmpfad eingetragen (z. B. `C:\Program Files\…\programm.exe`). Ältere Kacheln mit langen «shell:AppsFolder»-Adressen stellst du über Hauptmenü → «Startmenü-Kacheln auf echte Programmpfade umstellen…» um. Store-Apps, Steam und Webseiten bleiben unverändert.
- **Datei auf ein Programm ziehen** öffnet sie mit diesem Programm. Mit **Shift** wird sie stattdessen als neue Kachel hinzugefügt.
- **Dateien auf eine Ordner-Kachel ziehen** legt sie in diesen Ordner, wie im Explorer: auf demselben Laufwerk **verschieben**, auf ein anderes Laufwerk oder ins Netz **kopieren**. Mit **Shift** wird immer verschoben, mit **Strg** immer kopiert. Ein Hinweis unter der Kachel zeigt vor dem Loslassen, was passiert. Windows zeigt den Fortschritt, fragt bei gleichen Namen nach, und im Explorer lässt sich alles mit Strg+Z rückgängig machen. Dateien direkt aus einem Archiv (z. B. aus 7-Zip oder WinRAR gezogen) werden immer kopiert.
- **Als Kachel hinzufügen** will man etwas immer auf einem **leeren Platz**.
- **Webseiten** bekommen automatisch das Symbol der Seite (Favicon). Rechtsklick → «Favicon neu laden», falls es sich geändert hat.

## Eigenschaften einer Kachel {#tile}

Rechtsklick auf eine Kachel → «Eigenschaften…».

- **Beschriftung:** Text unter dem Icon.
- **Pfad / URL:** was gestartet wird. Auch Windows-Adressen wie `ms-settings:windowsupdate`, `shell:startup` oder `steam://…` sind möglich. Fügt man einen ganzen Befehl ein, z. B. `"G:\Port\App\Programm.exe" /open "test1"`, trennt DragLaunch ihn selbst: Der Pfad bleibt hier, `/open "test1"` kommt ins Feld «Argumente». Das klappt auch ohne Anführungszeichen, wenn die Programmdatei existiert (z. B. `C:\Program Files\…\app.exe -x`). Nur ein Pfad in Anführungszeichen, etwa von «Als Pfad kopieren» im Explorer, verliert einfach die Anführungszeichen. Webadressen und Ordner bleiben unverändert.
- **Argumente:** zusätzliche Angaben für das Programm, meistens leer.
- **Arbeitsordner:** Ordner, in dem das Programm startet. Manche Programme brauchen ihn.
- **Eigenes Icon:** .ico, .png, .exe oder `datei,nummer`. Leer = Windows-Icon. Eigene Icons werden in den Ordner `Icons` kopiert.
- **Als Administrator ausführen:** startet mit Administratorrechten (Windows fragt nach).
- **Klick auf Ordner:** nur bei Ordnern: im Explorer öffnen oder Inhalt als Liste zeigen.
- **Schon offen / läuft schon:** bei Ordnern: vorhandenes Explorer-Fenster nach vorne holen oder immer ein neues öffnen. Bei Programmen (ohne Argumente): laufendes Fenster nach vorne holen oder neu starten. Standard = wie in den Einstellungen.
- **Vor dem Starten nachfragen:** Standard = nur bei Herunterfahren, Neustart usw.; oder immer bzw. nie.
- **Fenster:** Normal, Minimiert oder Maximiert. «Minimiert» startet z. B. ein Skript gleich in der Taskleiste.

Weitere Einträge im Rechtsklick-Menü: «Dateispeicherort öffnen», «Bearbeiten» (bei .bat, .cmd, .ps1, .vbs, .reg), «Entfernen».

## Einblenden am Bildschirmrand {#edge}

DragLaunch liegt normalerweise hinter den anderen Fenstern und kommt nach vorne, wenn die Maus kurz in einer **Randzone** bleibt.

- In den Einstellungen wählst du die Ränder (unten, oben, links, rechts) und pro Rand den Bereich in Prozent, z. B. 0–30 = nur das linke Drittel.
- **Verzögerung:** wie lange die Maus am Rand bleiben muss. Verhindert versehentliches Einblenden.
- **Breite der Randzone:** wie breit der empfindliche Streifen ist.
- Solange die Einstellungen offen sind, zeigen lila-gelb gestreifte Balken die aktiven Zonen am Bildschirm.
- **Nicht über Vollbild-Apps** und **Programme, bei denen nicht eingeblendet wird** (z. B. VR oder Spiele) verhindern Störungen.
- **Nach dem Starten in den Hintergrund:** DragLaunch macht nach einem Start Platz für das gestartete Programm.
- **Schutz vor Zufallsklicks:** Ein Klick in den ersten 0,4 Sekunden, nachdem sich DragLaunch am Rand eingeblendet hat, startet nichts. Er galt fast sicher dem Fenster darunter.
- **Nur nach vorne kommen, wenn ich DragLaunch aufrufe** (Standard: ein): Versteckt, minimiert oder schliesst sich das aktive Fenster, gibt Windows den Fokus oft an das nächste Fenster weiter, und das kann DragLaunch sein. Typisch bei Screenshot-Programmen wie FastStone Capture, die sich vor der Aufnahme kurz verstecken. DragLaunch legt sich dann sofort wieder nach hinten. Randzone, Klick auf DragLaunch, Alt+Tab und die Taskleiste funktionieren wie gewohnt.

**Position:** Abstand vom linken und unteren Rand in den Einstellungen. Verschieben auch mit **Strg+Ziehen** auf einer leeren Stelle oder am Rahmen. «Position sperren» verhindert versehentliches Verschieben.

**Favoriten-Tab:** Für ein paar Kacheln, die man oft braucht, gibt es eine eigene Randzone, die DragLaunch gleich mit einem bestimmten Tab einblendet. Einschalten unter Einstellungen → «Favoriten-Tab»:
- **Welcher Tab:** irgendein vorhandener Tab, z. B. ein eigener Tab «Favoriten». Wird er umbenannt, bleibt die Wahl erhalten; wird er gelöscht, schaltet sich die Favoritenzone aus.
- **Randzonen:** wie bei den normalen Randzonen an jedem der vier Ränder einzeln aktivierbar, jeweils mit Bereich in Prozent, z. B. unten 70–100 % und zusätzlich links 0–20 %. Verzögerung und Breite gelten wie bei der normalen Randzone. In der Vorschau ist die Favoritenzone blau-weiss gestreift.
- Über die **normale Randzone** kommt immer der zuletzt benutzte normale Tab, nicht der Favoriten-Tab.
- Die beiden Zonen dürfen sich am selben Rand **nicht überschneiden** (aneinanderstossen ist erlaubt, z. B. 0–70 % und 70–100 %). Bei einer Überschneidung erscheint ein roter Hinweis mit dem Knopf «Automatisch anpassen», der die normale Zone kürzt. Beim Schliessen der Einstellungen wird nochmals gefragt.

## Schlaue Kacheln {#smart}

Manche Kacheln zeigen mehr als ein Icon:

- **Papierkorb:** zeigt voll oder leer an, der Tooltip nennt Anzahl und Grösse. Rechtsklick → «Papierkorb leeren». Dateien darauf ziehen löscht sie in den Papierkorb.
- **Eingabeaufforderung, PowerShell, Terminal:** auf ein Explorer-Fenster oder den Desktop ziehen öffnet sie direkt in diesem Ordner. Beim Ziehen zeigt ein Hinweis, welcher Ordner es wird.
- **Laufende Programme** bekommen einen Punkt unter der Kachel (abschaltbar in den Einstellungen). Ein Klick holt ihr Fenster nach vorne (siehe «Kacheln und Tabs»).
- **Lautstärke:** zeigt oben die aktuelle Lautstärke bzw. «stumm». Mausrad über der Kachel = lauter/leiser (2 % pro Raste), Klick = stumm schalten bzw. wieder ein. Gilt für das Standard-Ausgabegerät von Windows. Zu finden in den Windows-Funktionen unter «Werkzeuge».
- **Alle Explorer-Fenster schliessen:** schliesst mit einem Klick alle offenen Explorer-Ordnerfenster samt Tabs, ordentlich wie mit dem X. Taskleiste, Desktop, Dateidialoge anderer Programme und laufende Kopiervorgänge bleiben unberührt. Ein Hinweis zeigt, wie viele Fenster geschlossen wurden. Zu schnell aufgeräumt? Rechtsklick auf die Kachel → «Zuletzt geschlossene wieder öffnen». Zu finden in den Windows-Funktionen unter «Werkzeuge».
- **Herunterfahren und Neu starten:** Rechtsklick → «Zeitgesteuert» für 15 Minuten bis 3 Stunden oder «Andere Zeit …» mit Stunden und Minuten. Die Restzeit steht auf der Kachel; abbrechen per Rechtsklick oder im Hauptmenü. Dateien, die man darauf fallen lässt, werden ignoriert (das gilt auch für Abmelden, Ruhezustand und Energiesparen).

## Windows-Funktionen {#wintools}

Hauptmenü → «Windows-Funktion hinzufügen…» zeigt eine Liste fertiger Einträge in Gruppen:

- **Einstellungen und Systemsteuerung** (Windows Update, Bluetooth, Speicher usw.)
- **Verwaltung**, z. B. Datenträgerbereinigung, auch «mit Systemdateien» (startet als Administrator und zeigt die Systemdateien gleich an)
- **Energie und Sitzung:** Herunterfahren, Neu starten (mit oder ohne Rückfrage), Abmelden, Sperren, Ruhezustand, Bildschirm aus
- **Reparieren:** Explorer neu starten, Startmenü und Suche neu starten, Icon-Cache erneuern, DNS-Cache leeren
- **Werkzeuge** (z. B. Eingabeaufforderung, auch als Administrator; Zwischenablage leeren; Lautstärke; alle Explorer-Fenster schliessen), **Ordner**, **Steam-Spiele**, **Installierte Apps**

Gruppen auf- und zuklappen per Klick auf die Überschrift. Das Suchfeld findet mehrere Begriffe gleichzeitig. Einträge auswählen (mehrere mit Strg oder Shift) und «Hinzufügen» klicken, oder einen Eintrag doppelklicken. Er landet auf dem nächsten freien Platz und lässt sich danach beliebig verschieben. «Eigener Eintrag…» legt eine leere Kachel an.

Die Helfer unter «Reparieren» laufen ohne Batch-Dateien und ohne Konsolenfenster; danach erscheint kurz ein Hinweis beim Mauszeiger. Beim Neustart des Explorers gehen offene Explorer-Fenster zu.

## Ordner-Kacheln {#folders}

- Ein Klick öffnet den Ordner im Explorer **oder** zeigt seinen Inhalt als Liste zum direkten Öffnen. Die Wahl gilt für alle Ordner (Einstellungen) oder pro Kachel (Rechtsklick bzw. Eigenschaften).
- **Ordner schon offen:** Ist der Ordner bereits in einem Explorer-Fenster offen, holt DragLaunch dieses Fenster nach vorne (auch wenn es minimiert ist), statt ein zweites zu öffnen. Wer lieber jedes Mal ein neues Fenster will, stellt das in den Einstellungen um, für alle Ordner oder pro Kachel (Rechtsklick → «Wenn der Ordner schon offen ist» bzw. Eigenschaften). Liegt der Ordner in einem Explorer-Tab, der gerade nicht angezeigt wird, öffnet sich ein neues Fenster.
- **Shift+Klick** auf eine Ordner-Kachel öffnet den Ordner immer in einem neuen Explorer-Fenster, egal was eingestellt ist (auch bei Kacheln, die sonst die Liste zeigen).
- In der Liste öffnet ein Klick auf einen Unterordner diesen.
- Dateien auf eine Ordner-Kachel ziehen verschiebt oder kopiert sie dorthin (siehe «Ziehen und Ablegen»). Ist der Ordner gerade nicht erreichbar, passiert nichts.
- Schrift- und Icongrösse der Liste sind einstellbar.
- **Netzlaufwerke**, die gerade nicht erreichbar sind, zeigen eine Weltkugel. DragLaunch prüft regelmässig im Hintergrund und zeigt das richtige Icon, sobald sie wieder da sind.

## Einstellungen {#settings}

Hauptmenü → «Einstellungen…». Jede Änderung wirkt sofort und wird gleich gespeichert. Fährst du mit der Maus über eine Einstellung, erklärt ein Tooltip, was sie bewirkt.

- **Darstellung:** Schrift- und Icongrössen, Zellenbreite, Spalten und Zeilen, Grösse der Dialogfenster, Schriftgrösse der Menüs.
- **Sound** beim Klicken, Ablegen und Tab-Wechsel. Eigene .wav-Dateien in den Ordner `Sound` legen.
- **Farben** von Rahmen, Hintergrund, Tabs und Beschriftung.
- **Start:** Tab nach dem Start, Rückfrage vor Herunterfahren usw., Punkt für laufende Programme, Update-Prüfung beim Start.
- **Position und Einblenden:** siehe «Einblenden am Bildschirmrand».
- **Ordner:** siehe «Ordner-Kacheln».
- **Backup:** Speicherort der Backups.
- **Sprache:** Deutsch oder Englisch. Eigene Sprachen: eine .ini-Datei in den Ordner `Languages` legen.

## Backups und Einstellungsdatei {#backup}

- Alle Einstellungen und Kacheln stehen in **DragLaunch.ini** im App-Ordner (Hauptmenü → «App-Ordner öffnen»). Eigene Icons liegen im Ordner `Icons`.
- **Backup erstellen:** Hauptmenü → «Backup der Einstellungen erstellen». Jedes Backup ist ein Ordner `DragLaunch_JJJJMMTTa` mit INI und Icons.
- **Wiederherstellen:** Hauptmenü → «Backup wiederherstellen…».
- Den Speicherort wählst du in den Einstellungen. Ein Ordner, der ohnehin gesichert wird, ist am sichersten.
- Vor grösseren Umstellungen (z. B. «Startmenü-Kacheln auf echte Programmpfade umstellen…») legt DragLaunch selbst ein Backup an.
- **Mit Windows starten:** Hauptmenü → «Mit Windows starten (Autostart)».

## Updates {#update}

- Hauptmenü oder Info-Fenster → «Nach neuer Version suchen…» fragt bei GitHub nach der neuesten Version und zeigt, was neu ist.
- «Download-Seite öffnen» führt zur Release-Seite. Heruntergeladen wird nichts automatisch.
- **Update einspielen:** die ZIP-Datei über den bisherigen DragLaunch-Ordner entpacken. Einstellungen, Icons und Backups bleiben erhalten.
- In den Einstellungen lässt sich die Prüfung beim Start einschalten (standardmässig aus). Dann meldet sich DragLaunch nur bei einer neuen Version, und für jede Version nur einmal.

## Tastatur und Maus {#keys}

| Taste / Aktion | Wirkung |
| --- | --- |
| F1 | Hilfe, in einem Fenster gleich das passende Kapitel |
| Esc | DragLaunch in den Hintergrund; hebt eine Auswahl auf |
| Strg+Klick | Kachel auswählen (ohne zu starten) |
| Strg+A | alle Kacheln im Tab auswählen |
| Shift+Klick auf eine Ordner-Kachel | Ordner immer in einem neuen Explorer-Fenster öffnen |
| Shift+Klick auf eine Programm-Kachel | Programm immer neu starten, auch wenn es schon läuft |
| Mausrad über der Lautstärke-Kachel | lauter / leiser |
| Shift beim Ziehen | Kachel duplizieren |
| Shift beim Ablegen auf ein Programm | als neue Kachel hinzufügen statt öffnen |
| Dateien auf eine Ordner-Kachel ablegen | verschieben (gleiches Laufwerk) oder kopieren; Shift = verschieben, Strg = kopieren |
| Strg+Ziehen auf leerer Stelle | Fenster verschieben |
| Kachel über einem Tab halten | Tab wechseln |
| Rechtsklick auf leere Stelle | Hauptmenü |

## Fragen und Probleme {#faq}

**DragLaunch erscheint nicht am Bildschirmrand.**
Prüfe in den Einstellungen, ob ein Rand aktiv ist und die Maus im eingestellten Bereich liegt. Läuft ein Programm aus der Liste «Nicht einblenden, solange diese Programme laufen» oder eine Vollbild-App?

**Ein Icon hat einen weissen Rahmen oder ist unscharf.**
DragLaunch holt Icons wenn möglich direkt aus der Programmdatei. Wo Windows nur ein kleines Icon hat, kann man in den Eigenschaften ein eigenes Icon setzen. Hauptmenü → Windows-Funktionen → «Icon-Cache erneuern» hilft, wenn Icons veraltet sind.

**«Als Administrator» oder der Punkt für laufende Programme funktioniert bei einer Kachel nicht.**
Vermutlich stammt sie aus dem Startmenü. Hauptmenü → «Startmenü-Kacheln auf echte Programmpfade umstellen…».

**Ein Netzlaufwerk zeigt eine Weltkugel.**
Der Rechner oder das Laufwerk ist gerade nicht erreichbar. Sobald es wieder da ist, erscheint das richtige Icon von selbst.

**DragLaunch ist nach dem Einschalten des Monitors zu schmal.**
Startet Windows mit ausgeschaltetem Monitor, gilt kurz eine kleinere Auflösung. DragLaunch passt sich an, sobald die richtige Auflösung da ist. Sonst einmal am rechten Rand ziehen.

**Windows Defender meldet DragLaunch als Bedrohung.**
Selbst gebaute, nicht signierte Programme werden manchmal fälschlich erkannt. Im Windows-Sicherheitscenter unter «Schutzverlauf» den Eintrag öffnen und «Zulassen» bzw. «Wiederherstellen» wählen. Fehlalarme kannst du Microsoft melden: https://www.microsoft.com/wdsi/filesubmission

**Windows fährt unerwartet herunter.**
PowerShell öffnen und `Get-WinEvent -FilterHashtable @{LogName='System';Id=1074} -MaxEvents 5 | Format-List TimeCreated,Message` eingeben. Steht dort `shutdown.exe`, wurde per Befehl heruntergefahren. Im Start-Protokoll (siehe unten) sieht man dann, ob es eine DragLaunch-Kachel war: Solche Einträge sind mit `[ENERGIE]` markiert. Tipp: Bei Herunterfahren-Kacheln in den Eigenschaften «Vor dem Starten nachfragen» auf «Immer» stellen.

**Etwas funktioniert nicht wie erwartet.**
Im App-Ordner liegt die Datei `DragLaunch.log`. Sie enthält Fehlermeldungen und das **Start-Protokoll**: Jeder Start einer Kachel, jeder geöffnete Ordner und jeder durch die Klicksperre ignorierte Klick steht dort mit Uhrzeit (Zeilen mit `START`), dazu wie er ausgelöst wurde (Klick, Menü, Ablegen …). Wird die Datei grösser als 1 MB, wird sie als `DragLaunch.old.log` beiseitegelegt. Bitte bei einer Rückmeldung auf GitHub mitschicken.
