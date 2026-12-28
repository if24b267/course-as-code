# Lokaler End-to-End-Test (E2E) & Modul Upload (Normalfall)

Dieses Dokument beschreibt die Durchführung und Verifikation des **lokalen End-to-End-Tests (E2E)** von CourseAsCode. Der Fokus liegt dabei auf dem **Modul Upload im Normalfall**: der automatischen Erkennung des Moodle-Docker-Containers über das `--upload`-Flag und der vollautomatischen Wiederherstellung des Referenzkurses `exampleCourse`.

---

## 1. Testziel & Normalfall-Szenario

* **Testziel:** Vollständige Überprüfung der gesamten Pipeline von den YAML/Markdown-Quelldateien über die XML-Erzeugung und `.mbz`-Archivierung bis hin zum automatischen Moodle-Restore ohne manuelle Benutzerinteraktion.
* **Normalfall (Upload-Modul):**
  * Der Entwickler/Benutzer ruft CourseAsCode mit dem Flag `--upload` (oder `-u`) auf.
  * CourseAsCode sucht und identifiziert automatisch den laufenden Moodle-Docker-Container (z. B. `course-as-code-moodle-1`), ohne dass der genaue Containername per `--deploy` übergeben werden muss.
  * Das erstellte `.mbz`-Archiv wird in den Container transferiert, dort über Moodles native CLI (`admin/cli/restore_backup.php`) wiederhergestellt und temporäre Dateien werden rückstandsfrei bereinigt.

---

## 2. Testvoraussetzungen

1. **Docker Engine & Docker Compose:** Müssen lokal gestartet und funktionsfähig sein (`docker ps`).
2. **Lokale Moodle-Umgebung:** Die Moodle- und MariaDB-Container aus `docker-compose.yml` müssen laufen:
   ```bash
   # Im Projekt-Hauptverzeichnis:
   docker compose up -d
   ```
   Überprüfen mit:
   ```bash
   docker ps
   ```
   *Erwartete Ausgabe:* Zwei aktive Container (`...moodle...` und `...mariadb...`).
3. **.NET SDK:** .NET 10.0 SDK installiert (`dotnet --version`).

---

## 3. Schritt-für-Schritt Testablauf mit `exampleCourse`

### Schritt 1: Ausführen des E2E-Tests

Führen Sie CourseAsCode mit dem Referenzkurs `Documentation/exampleCourse` und dem `--upload`-Flag aus:

=== "Über dotnet run (Entwicklung)"
    ```bash
    dotnet run --project CourseAsCode/CourseAsCode.csproj -i "Documentation/exampleCourse" -o "output" --upload
    ```

=== "Über das kompilierte Binary (CLI)"
    ```bash
    CourseAsCode -i "Documentation/exampleCourse" -o "output" --upload
    ```

---

### Schritt 2: Verifikation der Konsolenausgabe

Während des Laufs führt CourseAsCode automatisch alle Schritte aus. Prüfen Sie die Konsolenausgabe:

1. **YAML-Parsing & Reader:**
   ```text
   Starting Reading - Path: ...\Documentation\exampleCourse, Format: YAML
   Reading YAML course from ...
   ```
2. **Writer & XML-Generierung:**
   ```text
   Course 'Introduction to Course as Code' successfully written to ...\output\moodleCourse
   ```
3. **Erstellung des Backup-Archivs:**
   ```text
   Creating MBZ file: ...\output\backup-moodle2-course-0-CaCIntro-YYYYMMDD-HHMM.mbz
   DONE!
   ```
4. **Automatischer Upload & Container-Erkennung:**
   ```text
   Restoring MBZ file to Moodle: ...\output\backup-moodle2-course-0-CaCIntro-YYYYMMDD-HHMM.mbz
   ```
5. **Erfolgsmeldung:**
   ```text
   Moodle course restore succeeded! Restored Course ID: <Kurs-ID>
   ```
   *(Die Kurs-ID ist eine fortlaufende Ganzzahl, z. B. `33`).*

---

### Schritt 3: Verifikation im Moodle-System

Um sicherzustellen, dass der Kurs in Moodle korrekt und vollständig importiert wurde, stehen zwei Prüfwege zur Verfügung:

#### Variante A: Prüfung über das Moodle Webinterface (UI)
1. Öffnen Sie im Browser: [http://localhost](http://localhost) (bzw. den konfigurierten Port).
2. Melden Sie sich als Administrator an (Bitnami Default: `user` / Standardpasswort).
3. Navigieren Sie zu **Website-Administration** > **Kurse** > **Kurse und Kategorien verwalten** > Kategorie **Verschiedenes** (*Miscellaneous*).
4. **Ergebnis:** Der Kurs **"Introduction to Course as Code"** ist vorhanden.
5. Öffnen Sie den Kurs und prüfen Sie die Aktivitäten:
   - Text- und Medienbereiche (Labels)
   - URLs und Datei-Ressourcen
   - Quizzes (Multiple Choice, etc.)
   - Aufgaben (Assignments)
   - Foren (Forums)
   - Abstimmungen (Choice) und Feedback

#### Variante B: Prüfung via Docker / Datenbank-Abfrage
Führen Sie im Terminal folgenden Befehl aus, um die wiederhergestellten Kurse direkt aus der Moodle-Datenbank abzufragen:

```bash
docker exec course-as-code-moodle-1 php -r 'define("CLI_SCRIPT", true); require("/opt/bitnami/moodle/config.php"); foreach ($DB->get_records_select("course", "shortname LIKE \"CaCIntro%\"") as $c) { echo "ID: $c->id | Fullname: $c->fullname | Shortname: $c->shortname" . PHP_EOL; }'
```

*Erwartete Ausgabe:*
```text
ID: <id> | Fullname: Introduction to Course as Code | Shortname: CaCIntro
```

---

### Schritt 4: Prüfung der Container-Bereinigung

CourseAsCode bereinigt die temporär in den Container kopierte `.mbz`-Datei automatisch im `finally`-Block. Überprüfen Sie, dass `/tmp` im Container keine verwaisten Archive enthält:

```bash
docker exec course-as-code-moodle-1 ls -la /tmp
```

*Ergebnis:* Es existieren keine verbleibenden `moodle_restore_*.mbz`-Dateien.

---

## 4. Testmatrix & Erweiterte Kurstests

Neben dem Standard-Referenzkurs `exampleCourse` wurden auch die weiteren Kurstypen im selben E2E-Verfahren erfolgreich getestet:

| Testkurs | Pfad | Besonderheiten / Testfokus | E2E-Status |
|---|---|---|---|
| **exampleCourse** | `Documentation/exampleCourse` | Standard-Features: Labels, Quizzes, Assignments, Forums, Choices, Feedback | **Erfolgreich** |
| **stproCourse** | `Documentation/stproCourse` | Große Mediendateien (`.mp4`-Videos), Folien-Ressourcen | **Erfolgreich** |
| **testCourse** | `Documentation/testCourse` | Umfassende Quiz-Fragetypen (Calculated, Regex, CodeRunner, Drag&Drop), Notenkategorien | **Erfolgreich** |

---

## 5. Fehlerszenarien & Troubleshooting (Edge Cases)

* **Container läuft nicht:**
  * *Symptom:* `Error: Moodle course restore failed: No running Moodle container found.`
  * *Lösung:* Starten Sie die Docker-Umgebung mit `docker compose up -d`.
* **Mehrere Moodle-Container aktiv:**
  * *Symptom:* Es soll gezielt in einen bestimmten Container wiederhergestellt werden.
  * *Lösung:* Nutzen Sie anstelle von `--upload` das Flag `--deploy <container-name>`.
* **Docker Daemon nicht erreichbar:**
  * *Symptom:* `docker: error during connect...`
  * *Lösung:* Stellen Sie sicher, dass Docker Desktop / der Docker Daemon läuft.
