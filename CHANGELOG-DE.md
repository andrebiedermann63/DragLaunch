# DragLaunch – Versionshistorie

Neueste Version zuoberst. Stand: 23.12.2026

## Version 57
- **Ganzen Befehl einfügen:** Fügt man im Eigenschaften-Fenster im Feld «Pfad / URL» einen ganzen Befehl ein, z. B. `"…\Programm.exe" /open "test1"`, trennt DragLaunch ihn selbst in Pfad und Argumente. Gilt für alle Programme. Pfade in Anführungszeichen (z. B. von «Als Pfad kopieren» im Explorer) verlieren ihre Anführungszeichen.

## Version 56
- **DragLaunch drängt sich nicht mehr vor:** Versteckt sich ein anderes Programm kurz, z. B. FastStone Capture vor einer Aufnahme, gab Windows den Fokus an DragLaunch weiter, und es landete im Vordergrund (und auf dem Screenshot). Jetzt legt es sich in diesem Fall sofort wieder nach hinten. Einstellbar unter «Einblenden über den Bildschirmrand» → «Nur nach vorne kommen, wenn ich DragLaunch aufrufe» (Standard: ein).

## Version 55
- **Alle Explorer-Fenster schliessen:** neue Funktion in den Windows-Funktionen unter «Werkzeuge». Schliesst mit einem Klick alle Explorer-Ordnerfenster samt Tabs; Taskleiste und Desktop bleiben unberührt. Per Rechtsklick auf die Kachel lassen sich die zuletzt geschlossenen Ordner wieder öffnen.

## Version 54
- **Favoriten-Tab mit eigener Randzone:** In den Einstellungen lässt sich ein Tab als Favoriten-Tab wählen und eigene Randzonen dafür festlegen, wie die normalen an allen vier Rändern einzeln aktivierbar, z. B. unten rechts. Bleibt die Maus dort, erscheint DragLaunch gleich mit diesem Tab. Über die normale Randzone kommt wie gewohnt der zuletzt benutzte normale Tab.
- Die beiden Zonen werden auf Überschneidungen geprüft; ein Knopf passt die normale Zone bei Bedarf automatisch an. In der Vorschau ist die Favoritenzone blau-weiss gestreift.
- Wird ein Tab umbenannt, bleiben Favoriten-Tab und Start-Tab richtig zugeordnet.

## Version 53
- **Start-Protokoll:** Jeder Start einer Kachel, jeder geöffnete Ordner und jede Herunterfahren-Aktion steht jetzt mit Uhrzeit und Auslöser (Klick, Menü, Ablegen …) in `DragLaunch.log`. Herunterfahren, Neustart usw. sind mit `[ENERGIE]` markiert. So lässt sich jederzeit nachvollziehen, was DragLaunch gestartet hat.
- **Schutz vor Zufallsklicks:** Ein Klick in den ersten 0,4 Sekunden, nachdem sich DragLaunch am Bildschirmrand eingeblendet hat, startet nichts mehr. Bisher konnte ein Klick, der eigentlich dem Fenster darunter galt, eine Kachel treffen.
- Dateien, die man auf eine Kachel für Herunterfahren, Neustart, Abmelden oder Ruhezustand fallen lässt, lösen diese nicht mehr aus.

## Version 52
- **Laufendes Programm nach vorne holen:** Läuft das Programm einer Kachel schon, holt ein Klick sein Fenster nach vorne (auch wenn es minimiert ist), statt es nochmals zu starten. Shift+Klick startet immer neu. Einstellbar für alle Kacheln (Einstellungen) oder pro Kachel (Rechtsklick bzw. Eigenschaften). Gilt für Programm-Kacheln ohne Argumente.
- **Lautstärke-Kachel:** neu in den Windows-Funktionen unter «Werkzeuge». Zeigt die aktuelle Lautstärke, Mausrad = lauter/leiser, Klick = stumm.
- **Pfad kopieren** im Rechtsklick-Menü einer Kachel.
- Im Eigenschaften-Fenster werden lange Bezeichnungen und Hinweise nicht mehr abgeschnitten.

## Version 51
- Startet Windows mit einer kleineren Auflösung (z. B. weil der Monitor beim Hochfahren noch aus war), wird DragLaunch nach dem Umschalten auf die richtige Auflösung wieder in voller Breite angezeigt und lässt sich wie gewohnt grösser ziehen. Bisher half nur ein Neustart von DragLaunch.

## Version 50
- **Ordner schon offen:** Ein Klick auf eine Ordner-Kachel holt ein bereits offenes Explorer-Fenster dieses Ordners nach vorne, statt ein zweites zu öffnen. In den Einstellungen (Bereich «Ordner») lässt sich stattdessen «Immer neues Fenster öffnen» wählen, und pro Kachel geht es über Rechtsklick oder die Eigenschaften.
- **Shift+Klick** auf eine Ordner-Kachel öffnet den Ordner immer in einem neuen Fenster.

## Version 49
- Dateien, die man direkt aus einem Archiv (z. B. 7-Zip, WinRAR) auf eine Ordner-Kachel zieht, werden jetzt dorthin kopiert. Bisher passierte nach dem Auspacken nichts.

## Version 48
- **Dateien auf eine Ordner-Kachel ziehen** legt sie jetzt in diesen Ordner, wie im Explorer: auf demselben Laufwerk verschieben, sonst kopieren. Mit Shift wird immer verschoben, mit Strg immer kopiert. Ein Hinweis unter der Kachel zeigt vorher, was passiert; Windows zeigt den Fortschritt und fragt bei gleichen Namen nach. Als Kachel hinzufügen: auf einen leeren Platz ziehen.

## Version 47
- **Hilfe:** Neues Hilfe-Fenster mit allen Funktionen, nach Themen geordnet und mit Suchfeld. Öffnen über Hauptmenü → «Hilfe… (F1)» oder die Taste **F1**. In den Einstellungen, den Eigenschaften einer Kachel oder den Windows-Funktionen zeigt F1 gleich das passende Kapitel. Die Hilfe funktioniert ohne Internet und ist auch auf GitHub lesbar (HELP-DE.md).

## Version 46
- **Tooltips:** Fährt man mit der Maus über einen Menüeintrag, eine Einstellung oder ein Feld in den Eigenschaften, erklärt ein kurzer Text, was es tut und wann man es braucht.
- Der Menüeintrag zum Umwandeln von Startmenü-Kacheln heisst jetzt verständlicher «Startmenü-Kacheln auf echte Programmpfade umstellen…».
- Geänderte Programmtexte kommen jetzt auch in schon vorhandenen Sprachdateien an. Texte, die du selbst angepasst hast, bleiben erhalten.

## Version 45
- Neu in den Windows-Funktionen: **Datenträgerbereinigung mit Systemdateien**. Startet als Administrator und zeigt gleich alle Systemdateien an – ohne den Umweg über „Systemdateien bereinigen“.

## Version 44
- Programme aus dem Startmenü, die man auf eine Kachel zieht, werden jetzt mit ihrem echten Programmpfad eingetragen (z. B. `C:\Program Files\PhotoCraft\photocraft.exe` statt einer langen `shell:AppsFolder\{…}`-Adresse). Dadurch funktionieren „Als Administrator ausführen“, der Punkt für laufende Programme und das Öffnen von Dateien per Drag & Drop zuverlässig.
- Für bestehende Kacheln: Hauptmenü → „Startmenü-Adressen in Programmpfade umwandeln“. Vorher wird automatisch ein Backup angelegt. Store-Apps, Steam-Spiele und Webseiten bleiben unverändert.
- Im README sind jetzt beide Vorbilder genannt: DragThing und CoolTabs von Alerma.

## Version 43
- Im Info-Fenster sind wieder alle Knöpfe sichtbar; vorher wurde der Knopf „GitHub“ links abgeschnitten.

## Version 42
- Programme, deren Icon Windows nicht lesen kann (z. B. EventGhost), zeigen jetzt ihr echtes Icon in voller Grösse statt eines kleinen Icons mit Rahmen. DragLaunch liest das Icon in diesem Fall selbst aus der Programmdatei.

## Version 41
- Neue eingebaute Funktionen in den Windows-Funktionen, ohne Batch-Dateien und ohne Konsolenfenster:
  - Gruppe „Reparieren“: **Explorer neu starten**, **Startmenü und Suche neu starten**, **Icon-Cache erneuern** (Windows und DragLaunch bauen ihre Icons neu auf), **DNS-Cache leeren**.
  - **Bildschirm aus** (unter „Energie und Sitzung“): schaltet die Monitore ab, Maus oder Taste weckt sie wieder.
  - **Zwischenablage leeren** (unter „Werkzeuge“).
- Nach der Ausführung erscheint kurz ein kleiner Hinweis beim Mauszeiger.

## Version 40
- Auch Einträge, für die Windows nur ein kleines Icon hat, erscheinen jetzt ohne weissen Rahmen.

## Version 39
- Weitere Icons erscheinen jetzt ohne weissen Rahmen: Bildschirmschoner (.scr) und von Windows automatisch erzeugte Startmenü-Einträge, z. B. „Configure … Screen Saver“.

## Version 38
- Neu in den Eigenschaften jeder Kachel: **Fenster – Normal, Minimiert oder Maximiert**. So startet z. B. ein .cmd-Skript gleich unten in der Taskleiste, ohne dass man dafür eine Verknüpfung braucht.
- Neu im Hauptmenü: **„Nach neuer Version suchen…“**. DragLaunch fragt bei GitHub die neueste Version ab und zeigt, was neu ist; „Download-Seite öffnen“ führt direkt zum Download. Heruntergeladen oder installiert wird nichts automatisch.
- In den Einstellungen lässt sich die Prüfung auch beim Start einschalten (standardmässig aus). Dann meldet sich DragLaunch nur, wenn es eine neue Version gibt, und für jede Version nur einmal.
- Das Info-Fenster hat jetzt Knöpfe für die GitHub-Seite und die Update-Prüfung sowie einen Hinweis zur Lizenz.

## Version 37
- Das zeitgesteuerte Herunterfahren und Neu starten ist zurück. Neu gibt es unter „Zeitgesteuert“ den Eintrag „Andere Zeit …“: Stunden und Minuten frei eingeben (z. B. 6 Stunden 13 Minuten), das Fenster zeigt gleich an, um welche Uhrzeit es so weit ist. Die zuletzt eingegebene Zeit wird gemerkt.

## Version 36
- Das zeitgesteuerte Herunterfahren und Neu starten ist wieder entfernt. DragLaunch bleibt ein Launcher; für Timer gibt es eigene kleine Tools. Die Kacheln zum Herunterfahren und Neu starten bleiben wie gehabt.

## Version 35
- Der Hinweis beim Ziehen („… öffnen in: …“) hat jetzt die Schriftgrösse der Kacheln.
- Neu im Rechtsklick-Menü von Skript-Kacheln (.bat, .cmd, .ps1, .vbs, .reg): „Bearbeiten“.

## Version 34
- Das Papierkorb-Icon wechselt jetzt zuverlässig zwischen leer und voll.
- Beim Ziehen einer Kachel aus dem Fenster heraus sieht man sie weiterhin neben dem Mauszeiger; bei cmd/PowerShell/Terminal steht darunter, in welchem Ordner sie sich öffnen wird.

## Version 33
- Papierkorb-Kachel: zeigt voll oder leer an, Tooltip mit Anzahl und Grösse, per Rechtsklick leeren, Dateien hineinziehen löscht sie in den Papierkorb.
- cmd, PowerShell und Terminal auf ein Explorer-Fenster oder den Desktop ziehen: öffnet sich direkt in diesem Ordner (auch als Administrator). Ein Ordner auf die Kachel gezogen geht ebenfalls.
- Laufende Programme bekommen einen Punkt unter der Kachel (abschaltbar in den Einstellungen).
- Herunterfahren und Neu starten zeitgesteuert (15 Minuten bis 3 Stunden) mit Restzeit auf der Kachel; jederzeit abbrechbar.

## Version 32
- Tabs lassen sich per Drag & Drop umsortieren: Tab anklicken und nach links oder rechts ziehen.

## Version 31
- Eingabeaufforderung, PowerShell und Terminal gibt es jetzt auch „als Administrator“.
- Neu in „Windows-Funktion hinzufügen“: Windows-Tools, Windows-Features aktivieren oder deaktivieren, Benutzerkonten (netplwiz), Erweiterte Systemeinstellungen, Geräte und Drucker, Anmeldeinformationsverwaltung sowie die Ordner Desktop, Dokumente, Bilder, AppData, Senden an, Autostart (alle Benutzer), TEMP und Schriftarten.
- Die Suche findet auch Programmnamen: „cmd“ findet die Eingabeaufforderung.

## Version 30
- Herunterfahren und Neu starten gibt es jetzt je mit Rückfrage und sofort, mit eigenen Icons.
- Für jede Kachel lässt sich in den Eigenschaften festlegen, ob vor dem Starten nachgefragt wird (Standard, immer, nie).

## Version 29
- Der Tab nach dem Start ist in den Einstellungen wählbar (oder wie bisher der zuletzt verwendete).
- Einstellungen: Beim Eintippen von Werten bleibt der Fokus im Feld, mehrstellige Zahlen lassen sich wieder am Stück eingeben.
- Die Randzonen-Anzeige ist breiter und lila/gelb gestreift, dadurch gut sichtbar.
- Suche in „Windows-Funktion hinzufügen“ mit mehreren Begriffen: „kurz izen“ findet „Kurznotizen“.

## Version 28
- „Windows-Funktion hinzufügen“: Der Rollbalken verhält sich bei zugeklappten Gruppen wieder normal.

## Version 27
- Neue Gruppe „Energie und Sitzung“ in „Windows-Funktion hinzufügen“: Herunterfahren, Neu starten (auch in die erweiterten Startoptionen), Abmelden, Ruhezustand, Energie sparen, Sperren.
- Vor Herunterfahren, Neustart, Abmelden usw. fragt DragLaunch nach (abschaltbar in den Einstellungen).
- Weitere Werkzeuge: Explorer, Editor, Lautstärkemixer, Zeichentabelle, Bildschirmlupe, Remotedesktop, Systemkonfiguration, Systemwiederherstellung, DirectX-Diagnose, Speicherdiagnose.

## Version 26
- Jedes Backup ist jetzt ein Ordner (DragLaunch_JJJJMMTT + Buchstabe) mit den Einstellungen und allen eigenen Icons. Wiederherstellen holt beides zurück.
- Ältere Backups (nur Einstellungen) lassen sich weiterhin wiederherstellen.
- build.bat warnt, wenn sie versehentlich in den Programmordner entpackt wurde.

## Version 25
- Der Speicherort der Backups ist in den Einstellungen wählbar, z. B. ein Ordner, der ohnehin gesichert wird. Leer = wie bisher im Ordner „Backup“.
- Beim Wiederherstellen erscheinen auch die älteren Backups am bisherigen Ort.

## Version 24
- Eigene und lokale Icons erscheinen sofort, Netzwerk-Icons werden separat geladen und halten nichts mehr auf.
- Netzwerk-Computer, Freigaben und Netzlaufwerke werden alle 20 Sekunden geprüft: erreichbar zeigt das echte Icon, offline die Weltkugel.
- Netzwerk-Computer werden schneller geprüft (höchstens 1,5 s).

## Version 23
- Zwölf neue Klick-Sounds (01 Tick … 12 Tick) ersetzen die bisherigen drei.

## Version 22
- Mehrere Kacheln mit Strg+Klick auswählen (Strg+A = alle). Die Auswahl gemeinsam verschieben oder mit Shift kopieren, auch in einen anderen Tab.
- Rechtsklick auf die Auswahl: alle starten, gemeinsam einfärben, Farbe entfernen, in Tab verschieben oder kopieren, entfernen.
- „Windows-Funktion hinzufügen“: Gruppen auf- und zuklappbar, Knöpfe „Alle aufklappen“ und „Alle zuklappen“.

## Version 21
- Solange die Einstellungen offen sind, zeigen rote Balken die Randzonen direkt am Bildschirmrand.
- Rund 50 weitere Windows-Einstellungsseiten und die Datenträgerbereinigung in „Windows-Funktion hinzufügen“.

## Version 20
- Schnellerer Tab-Wechsel: Kacheln erscheinen sofort, Icons werden im Hintergrund nachgeladen.
- Langsame Tab-Wechsel und Icons werden im Protokoll vermerkt.

## Version 19
- Zwischen den Kacheln bleibt ein schmaler Abstand, Farben füllen nur noch die Kachel selbst.

## Version 18
- Netzwerk-Freigaben bekommen beim Hineinziehen automatisch einen Namen.

## Version 17
- Kurze Meldung „… ist nicht erreichbar.“, wenn ein Netzwerkziel nicht antwortet.

## Version 16
- Netzwerk-Computer und Shell-Ordner lassen sich zuverlässig hineinziehen.

## Version 15
- „Netzwerk“ in „Windows-Funktion hinzufügen“ unter Ordner.

## Version 14
- Tabfarben, die Schrift passt sich automatisch an.
- Netzwerk-Computer (\\SERVER) hineinziehen und öffnen.

## Version 13
- Die Beschriftung wird auf hellen Kachelfarben automatisch schwarz.

## Version 12
- Kachelfarben.
- Schriftgrösse der Menüs einstellbar.
- „In den Hintergrund“ im Menü und mit Esc.

## Version 11
- Backups im Unterordner „Backup“.
- Einstellbarer Klick-Sound aus dem Ordner „Sound“.

## Version 10
- Nach dem Starten eines Programms geht DragLaunch in den Hintergrund.
- Randzone pausiert bei bestimmten Programmen (z. B. VR).
- Schutz vor Hängern bei nicht erreichbaren Netzlaufwerken.

## Version 09
- Webseiten bekommen automatisch ihr Favicon; „Favicon neu laden“ im Rechtsklick-Menü.

## Version 08
- Nach dem Einblenden geht DragLaunch beim Klick auf ein anderes Fenster wieder dahinter.

## Version 07
- Deutsch und Englisch über Sprachdateien, umschaltbar in den Einstellungen.

## Version 06
- Verknüpfungen (.lnk, .url) werden beim Hineinziehen aufgelöst, das Icon wird übernommen.

## Version 05
- Store-Apps und Startmenü-Einträge mit sauberen Icons ohne Rahmen.

## Version 04
- Steam-Spiele hinzufügen.

## Version 03
- Programm-Icons ohne weisse Rahmen.

## Version 02
- Icons mit Shift duplizieren.

## Version 01
- Erste nummerierte Version: Info-Fenster, Dialoge vergrösserbar.
