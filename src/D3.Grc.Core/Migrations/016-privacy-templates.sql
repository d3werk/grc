-- Original work documents for the desktop privacy register.
INSERT INTO Templates (Id, Kind, Title, SourceId, Locator, Body, Revision) VALUES
('D3-PRIVACY-VVT-CONTROLLER', 'WorkInstruction', 'Verzeichnis der Verarbeitungstätigkeiten für Verantwortliche', 'GDPR',
 'Art. 4 Nr. 7, Art. 26 und Art. 30 Abs. 1, 3 bis 5 DSGVO',
 '## Registerblatt und Verantwortung

[VVT-ID, Bezeichnung, Rechtsträger, Organisationseinheit, Geltungsbereich, Fassung, bearbeitende und freigebende Rolle] erfassen. Der Fachbereich bestätigt die tatsächlichen Abläufe. Die Datenschutzkoordination prüft die Angaben und verfolgt Änderungen. Mehrere beteiligte Rechtsträger nach ihrer tatsächlichen Verantwortung einordnen und bei gemeinsamer Verantwortung [Vereinbarung und Zuständigkeiten] referenzieren.

## Verarbeitung beschreiben

| Angaben | Konkret ausfüllen |
| --- | --- |
| Beteiligte und Kontakte | [Name und Kontaktdaten des Verantwortlichen, gegebenenfalls gemeinsam Verantwortliche, Vertreter und Datenschutzbeauftragter] |
| Zwecke und Abläufe | [Zwecke einzeln, Beginn, Ende, Systeme und Datenweitergaben] |
| Betroffene und Daten | [Personengruppen und Datenkategorien, einschließlich gesondert bewerteter Kategorien] |
| Empfänger | [Kategorien von Empfängern, einschließlich in Drittländern oder internationalen Organisationen] |
| Drittlandbezug | [Drittland oder internationale Organisation, Datenfluss und Kapitel-V-Prüfung. Bei Art. 49 Abs. 1 Unterabs. 2 die erforderliche Dokumentation der Garantien referenzieren.] |
| Löschung | [Soweit möglich vorgesehene Fristen je Datenkategorie, Fristbeginn und Verweis auf Löschregel] |
| Technische und organisatorische Maßnahmen | [Soweit möglich allgemeine Beschreibung, konkrete Controls und aktueller Prüfstand als Verweis] |
| Weitere Prüfakte | [Rechtsgrundlage je Zweck, Art.-9- oder Art.-10-Prüfung bei Bedarf, Information, AVV, DSFA-Entscheidung und offene Maßnahmen] |

## Freigabe und Pflege

Stimmen Sie Registereintrag, Datenfluss und tatsächliche Dienste mit dem Fachbereich ab. Kommt die Ausnahme für Organisationen mit weniger als 250 Beschäftigten in Betracht, prüfen Sie Art. 30 Abs. 5 je Verarbeitung. Berücksichtigen Sie insbesondere Risiken für Personen, die Häufigkeit der Verarbeitung und besondere Datenkategorien oder strafrechtliche Daten. Benennen Sie für offene Punkte einen Verantwortlichen und einen Termin. Aktualisieren Sie den Eintrag bei Änderungen von Zweck, System, Daten, Empfängern oder Löschregeln. Das Verzeichnis in schriftlicher oder elektronischer Form für Anfragen der Aufsicht verfügbar halten.', 1),

('D3-PRIVACY-VVT-PROCESSOR', 'WorkInstruction', 'Verzeichnis der Verarbeitungskategorien für Auftragsverarbeiter', 'GDPR',
 'Art. 4 Nr. 8, Art. 28 und Art. 30 Abs. 2 bis 5 DSGVO',
 '## Auftragsbezogenes Registerblatt

Führen Sie das Blatt je Auftraggeber oder referenzieren Sie wiederverwendbare Verarbeitungskategorien eindeutig je Verantwortlichem. Kennung [VVT-AV-ID], verantwortliche Rolle [Betrieb], Stand [Datum], Vertragsbezug [AVV-ID und Fassung]. Prüfen Sie eigene Zwecke in einem separaten Verantwortlichen-Eintrag.

| Angaben | Konkret ausfüllen |
| --- | --- |
| Beteiligte Stellen | [Name und Kontaktdaten des Auftragsverarbeiters und jedes Verantwortlichen, für dessen Auftrag die Tätigkeiten erfolgen, gegebenenfalls jeweilige Vertreter und Datenschutzbeauftragte] |
| Verarbeitungskategorien | [Kategorie je Verantwortlichem, etwa Hosting, Support oder Abrechnung im Auftrag, mit tatsächlich freigegebenen Systemen] |
| Dokumentierte Weisungen | [Bezug und Fassung, zulässige Vorgänge und Eskalation bei unklarem Auftrag] |
| Unterauftragsverarbeitung | [Anbieter, Leistungsanteil, Freigabe, Datenwege, Betriebs- und Supportorte] |
| Drittlandbezug | [Drittland oder internationale Organisation, transferrelevante Tätigkeit und geprüftes Instrument. Erforderliche Dokumentation für Art. 49 Abs. 1 Unterabs. 2 verlinken.] |
| Schutzmaßnahmen | [Soweit möglich allgemeine Beschreibung der technischen und organisatorischen Maßnahmen je Kategorie] |
| Änderungen und Auskunftsfähigkeit | [Version, Datum, Nachweis, Meldeweg an den Verantwortlichen, Freigabestatus und nächste Prüfung] |

## Durchführen und nachhalten

1. Leistungsbeschreibung, Weisungen und Betriebsinventar abgleichen. Für Support mit Zugriff auf Inhaltsdaten Rollen, Regionen, Protokollierung und Freigabegrenzen erfassen.
2. Änderung beim Unterauftrag, bei einer Betriebsregion oder beim tatsächlichen Leistungsumfang der zuständigen Stelle melden. Vertragsfreigabe und Registerpflege mit derselben Änderungs-ID dokumentieren.
3. Beendigung, Rückgabe oder Löschung nach Vertrags- und Weisungsstand belegen. Offene Nachweise und Aufbewahrungsausnahmen schriftlich mit zuständiger Stelle klären.

Freigabe [Rolle und Datum]. Nachweise [Auftragsliste, Zeichnungsfassung, vereinbarte TOM, Löschprotokoll und letzte Änderungsmeldung].', 1),

('D3-PRIVACY-DSFA-SCREENING', 'WorkInstruction', 'Schwellenprüfung zur Datenschutz-Folgenabschätzung', 'GDPR',
 'Art. 35 Abs. 1, 3 bis 6 und 11 DSGVO sowie einschlägige Listen der zuständigen Aufsicht',
 '## Entscheidungsvorbereitung

[Screening-ID, VVT-ID, neue Verarbeitung oder Änderung, Zweck, Personengruppen, Datenkategorien, Umfang, Häufigkeit, Orte und Einführungstermin] festhalten. Der Fachbereich beschreibt den geplanten Ablauf und die Folgen fehlerhafter oder unerwarteter Nutzung. Datenschutz prüft die Kriterien und dokumentiert bei Benennung den Rat des Datenschutzbeauftragten. Die zuständige Rolle des Verantwortlichen entscheidet und setzt die Wiedervorlage.

| Prüffrage | Entscheidung und Nachweis |
| --- | --- |
| Bewertung von Personen | [Systematische und umfassende automatisierte Bewertung einschließlich Profiling, darauf beruhende Entscheidungen, rechtliche oder ähnlich erhebliche Wirkung] |
| Besonders schutzbedürftige Daten | [Umfang, besondere Kategorien, strafrechtlicher Bezug, Personenbezug und technische Auswertung] |
| Beobachtung | [Überwachung öffentlich zugänglicher Bereiche, Systematik, Dauer, Reichweite und Personenkreis] |
| Weitere Umstände | [Vulnerable Gruppen, Verknüpfung von Beständen, neue Technik oder erschwerter Zugang zu einer Leistung. Auswirkung für Personen begründen.] |
| Listen und Quellen | [Zuständige Aufsicht, aktuelle Fundstelle mit Datum, einschlägiger Eintrag oder begründete Einordnung] |
| Ergebnis | [DSFA erforderlich, nachvollziehbar entbehrlich oder Entscheidung offen. Gründe, Belege und Zuständigkeit festhalten.] |

## Auslösen und wieder prüfen

Bei voraussichtlich hohem Risiko für Rechte und Freiheiten eine DSFA vor der Verarbeitung veranlassen. Halten Sie auch ein negatives Ergebnis anhand der Fakten und Kriterien fest. Bei einer offenen Entscheidung tragen Sie die fehlenden Informationen, die Zuständigkeit und den Klärtermin vor der geplanten Freigabe ein. Erfassen Sie Änderungen an Zweck, Umfang, Technik, Datenverknüpfung oder Risiken als neue Auslöser. Vorherigen Stand, Stellungnahmen, Entscheidung und Termin referenzieren.', 1),

('D3-PRIVACY-DSFA-FULL', 'Guidance', 'Datenschutz-Folgenabschätzung durchführen und freigeben', 'GDPR',
 'Art. 35 Abs. 2, 7 bis 9 und 11 sowie Art. 36 DSGVO',
 '## Auftrag und Ist-Plan

[DSFA-ID, VVT-ID, Projekt, Stand, Freigabebedarf und Bezug zur Schwellenprüfung] erfassen. Ein Datenfluss verknüpft Schritte, Zwecke, Rechtsgrundlagen, Personengruppen, Systeme, Empfänger, Speicherorte und Löschereignisse. Bei einem verfolgten berechtigten Interesse dieses konkret beschreiben und die Abwägung referenzieren.

## Erforderlichkeit und Verhältnismäßigkeit

Prüfen Sie je Zweck geeignete Alternativen mit geringerem Datenumfang, kürzerer Speicherung oder geringerem Zugriff. Halten Sie Auswahl, Begründung und verbleibende Belastung je Personengruppe fest. Prüfen Sie den tatsächlichen Zugang zu Information und Betroffenenrechten sowie die Folgen für Personen, wenn Daten fehlerhaft, unvollständig oder zu lange verfügbar sind.

| Szenario und Personengruppe | Folgen und Ausgangsrisiko | Maßnahme und Prüfnachweis | Restrisiko und Entscheidung |
| --- | --- | --- | --- |
| [Fehler, Missbrauch oder Ausfall] | [Schwere, Wahrscheinlichkeit, Datenbasis und Unsicherheit] | [Control, zuständige Rolle, Testdatum und Ergebnis] | [Verbleibende Folgen, Bewertung, Begründung und Termin] |
| [Ungewollte Auswertung oder Offenlegung] | [Konkrete Nachteile aus Sicht der betroffenen Personen] | [Einschränkung, Negativtest und beobachtetes Verhalten] | [Bewertung nach Maßnahmen und Entscheidung] |

## Entscheidung und Konsultation

Die Projektverantwortung stellt den geprüften Sachverhalt zusammen. Halten Sie bei Benennung den Rat des Datenschutzbeauftragten fest. Dokumentieren Sie gegebenenfalls berücksichtigte Verhaltensregeln sowie die Einholung der Sicht betroffener Personen oder ihrer Vertretung, soweit angemessen. Prüfen Sie Risiken je Personengruppe nach Maßnahmen anhand nachvollziehbarer Nachweise. Bei verbleibendem hohen Risiko die vorherige Konsultation nach Art. 36 prüfen und vor Beginn der betreffenden Verarbeitung durchführen, wenn die Voraussetzungen vorliegen. Die zuständige Rolle des Verantwortlichen entscheidet über Auflagen, Änderungen und Freigabe.

Freigabeakte [Datenfluss, Alternativen, Bewertungsmethode, Maßnahmen mit Wirksamkeitsbelegen, Stellungnahmen, Entscheidung und ggf. Konsultationsunterlagen]. Bei einer Änderung des Verarbeitungsrisikos die fortbestehende Aussagekraft erneut prüfen und die Entscheidung versionieren.', 1),

('D3-PRIVACY-RIGHTS', 'Procedure', 'Betroffenenanfragen prüfen, beantworten und nachhalten', 'GDPR',
 'Art. 12 bis 22 DSGVO, bei Auftragsverarbeitung zusätzlich Art. 28 Abs. 3 Buchst. e',
 '## Eingang und Fristen

[Fall-ID, Eingang mit Zeitzone, Kanal, betroffener Rechtsträger, angefragtes Recht, betroffene Systeme, Zuständigkeit und Vertretung] erfassen. Die Bearbeitung unverzüglich anstoßen. Antwortfälligkeit grundsätzlich ab Eingang berechnen und den Ablauf eines Monats dokumentieren. Bei einer aufgrund Komplexität oder Anzahl erforderlichen Verlängerung um bis zu zwei weitere Monate die Person innerhalb des ersten Monats über Verlängerung und Gründe informieren. Fristfragen bei unklarem Eingang oder Zweifel an der Identität ausdrücklich klären und protokollieren.

## Rechte und Sachverhalt klären

| Schritt | Entscheidung oder Arbeitsnachweis |
| --- | --- |
| Identität und Vertretung | [Angemessene Prüfung, bei begründeten Zweifeln erforderliche zusätzliche Angaben, Umgang mit Identitätsbelegen] |
| Rechte und Schutz Dritter | [Auskunft, Berichtigung, Löschung, Einschränkung, Übertragbarkeit, Widerspruch oder Automatisierung. Je Recht Voraussetzungen, Grenzen und Rechte Dritter prüfen.] |
| Vollständiger Suchauftrag | [Systeme, Datenquellen, Auftragsverarbeiter, Zeitraum, Suchlogik und Rückmeldungen der Fachstellen] |
| Entscheidung und Freigabe | [Umfang, bestätigte Erfüllung, geprüfte Einschränkung, Begründung und Freigabe] |
| Zustellung und Umsetzung | [Version, sicherer Kanal, Versandbeleg, Empfängerkommunikation und technische Umsetzung] |

Bei Auskunft den Zugriff auf eine geeignete Kopie personenbezogener Daten und die erforderlichen Begleitinformationen prüfen. Bei Berichtigung, Löschung oder Einschränkung die Mitteilung an Empfänger nach Art. 19 einschließlich der dortigen Grenzen prüfen und Empfänger auf Verlangen benennen. Übertragbarkeit auf ihre konkreten Voraussetzungen prüfen, einschließlich Datenbasis, Automatisierung, Rechtsgrundlage und Machbarkeit einer direkten Übermittlung. Wenn keine Maßnahme ergriffen wird, Gründe sowie Beschwerde- und Rechtsbehelfsmöglichkeiten im vorgesehenen Rahmen mitteilen. Die Entscheidung über ein etwaiges Entgelt oder eine Ablehnung auf die einschlägigen Voraussetzungen und belastbare Belege stützen.

## Abschluss

Musterantwort und tatsächliche Fallantwort getrennt versionieren. Antwort, Umsetzung, Fälligkeit, Nachweise und bewertete Ausnahmen zu [Fall-ID] referenzieren. Auftragsverarbeiter unterstützen nach Vereinbarung, erfassen den Eingang und leiten die Anfrage an die zuständige Stelle weiter.', 1),

('D3-PRIVACY-INCIDENT-RECORD', 'WorkInstruction', 'Datenschutzvorfall erfassen und Meldeentscheidung festhalten', 'GDPR',
 'Art. 4 Nr. 12, Art. 33 und 34 DSGVO',
 '## Fallkopf und Zeitlinie

[Vorfall-ID, Rechtsträger und Rolle, Meldestelle, Rufbereitschaft, mögliche Verarbeitung und Meldekanal] ausfüllen. Erste Auffälligkeit, interne Entdeckung, Eingang und Zeitpunkt der Kenntniserlangung jeweils mit Zeitzone, Quelle und Begründung erfassen. Zeitpunkte bei neuer Erkenntnis nachvollziehbar korrigieren. Technische Eindämmung und datenschutzrechtliche Bewertung parallel verfolgen.

| Prüfung | Arbeitseintrag |
| --- | --- |
| Betroffene Daten und Personen | [Kategorien, ungefährer Umfang, bestätigte oder geschätzte Zahlen, mögliche Empfänger] |
| Auswirkung auf Schutzziele | [Verlust, Veränderung, Verfügbarkeit, unbefugte Offenlegung oder unberechtigter Zugang] |
| Folgen und Schutz | [Konkrete mögliche Folgen für Personen, Schutzmaßnahmen, ihre belegte Wirkung und Restunsicherheit] |
| Rolle und Eskalation | [Verantwortlicher oder Auftragsverarbeiter, Entscheidungsrolle, Vertretung und Kontakt] |
| Entscheidungen | [Meldung an Aufsicht, Benachrichtigung Betroffener, Begründung je Entscheidung, Beleg und nächste Prüfung] |

## Frist und Zustellung

Der Verantwortliche bewertet, ob die Verletzung voraussichtlich ein Risiko für Rechte und Freiheiten zur Folge hat. Die Aufsichtsmeldung bei Vorliegen der Voraussetzungen unverzüglich und möglichst binnen 72 Stunden nach Kenntniserlangung vornehmen. Bei Überschreitung Gründe dokumentieren und der Meldung beifügen. Unvollständige Angaben im vorgesehenen Verfahren nachreichen. Ein Auftragsverarbeiter informiert den Verantwortlichen unverzüglich nach Bekanntwerden des Vorfalls und unterstützt nach Vertrag. Für die Information Betroffener das voraussichtlich hohe Risiko, den vorgesehenen Zeitpunkt und mögliche Ausnahmen aus Art. 34 gesondert prüfen.

## Abschlussakte

Verletzung, Auswirkungen und Abhilfemaßnahmen dokumentieren. Tatsachen und Annahmen unterscheiden. Meldezeitpunkt, genehmigte Fassung, Empfänger, Übermittlungsnachweis, bestätigte Korrekturen und Wiederholungsprüfung unter derselben Vorfall-ID referenzieren.', 1),

('D3-PRIVACY-INCIDENT-ADDENDUM', 'WorkInstruction', 'Nachmeldung und Betroffeneninformation bei Datenschutzvorfällen', 'GDPR',
 'Art. 33 Abs. 3 bis 5 und Art. 34 DSGVO',
 '## Ergänzungsblatt zum Ausgangsfall

[Vorfall-ID, Melde-ID der Aufsicht, Ausgangsversion und Versandzeit, verantwortliche Rolle, Ergänzungsversion und Zeitstempel] erfassen. Je neuer Erkenntnis Datum, Quelle und Auswirkungen auf die Risikoeinschätzung dokumentieren. Korrigierte Angaben mit Fundstelle zur vorherigen Version abgleichen.

| Kommunikation | Auszufüllende Angaben |
| --- | --- |
| Änderung am Sachverhalt | [Bestätigte Ergänzung, ursprüngliche Angabe, Ursache und Beleg] |
| Aktualisierte Risikobeurteilung | [Betroffene Kategorien, ungefährer Umfang, Folgen, Schutzmaßnahmen und verbleibende Unsicherheit] |
| Ergänzung an Aufsicht | [Zuständige Aufsicht, Art der Verletzung, Kontakt, wahrscheinliche Folgen und ergriffene oder geplante Maßnahmen] |
| Information Betroffener | [Verständliche Beschreibung, Kontakt, wahrscheinliche Folgen und Abhilfemaßnahmen. Mögliche eigene Schutzschritte klar benennen.] |
| Ausnahme oder Alternativweg | [Geprüfte Voraussetzungen aus Art. 34 Abs. 3, Tatsachenbelege, Alternative und Entscheidung] |
| Versand | [Autorisierte Rolle, Datum, Kanal, Version, Empfangsbeleg und Wiedervorlage] |

## Nachmeldung und neue Entscheidung

Liegen erforderliche Angaben erst später vor, diese ohne unangemessene weitere Verzögerung gestaffelt nachreichen. Die nächste Prüfung und die Zuständigkeit für offene Ermittlungen festlegen. Bei neuer Erkenntnis das Risiko und die Benachrichtigungspflicht erneut bewerten. Eine Ausnahme wegen wirksamer Schutzmaßnahmen, nachträglich beseitigten hohen Risikos oder unverhältnismäßigen Aufwands anhand konkreter Belege prüfen. Bei unverhältnismäßigem Aufwand die geeignete öffentliche Bekanntmachung oder eine vergleichbar wirksame Maßnahme planen und dokumentieren, soweit die Voraussetzungen erfüllt sind.

Vor Abschluss den Zusammenhang zwischen Zeitlinie, Entscheidungen, versandten Fassungen, Ursachenanalyse und Aufgaben nachvollziehen. [Aufbewahrung, Zugriff, abschließende Freigabe und Termin des Wirksamkeitstests] vermerken.', 1),

('D3-PRIVACY-TOM-TEST', 'Standard', 'Technische und organisatorische Maßnahmen dokumentieren und testen', 'GDPR',
 'Art. 5 Abs. 1 Buchst. f, Art. 25 und Art. 32 DSGVO',
 '## Kontrollziel und Geltung

[TOM-ID, betroffene VVT-IDs, Datenwege, Risiko für Personen, angewandte Maßnahme, Kontrollverantwortung, Prüfturnus und Freigabe] erfassen. Schutzbedarf, Eintrittswahrscheinlichkeit und Schwere, Stand der Technik, Implementierungsaufwand und konkrete Verarbeitung zur Auswahl und Prüfung angemessener Maßnahmen heranziehen.

| Kontrollziel | Prüfschritt und Erfolgskriterium | Nachweis und Verantwortliche |
| --- | --- | --- |
| Zugriffe wirksam begrenzen | [Effektive Rechte gegen Freigabe prüfen, Stichprobe einschließlich Rollenwechsel und Austritt] | [Sachlich geeigneter Auszug, Datum, geprüfte Objekte und Ergebnis] |
| Vertraulichkeit von Kopien schützen | [Verschlüsselung oder Pseudonymisierung im konkreten Datenfluss prüfen, Schlüssel- und Zuordnungstrennung nachvollziehen] | [Konfiguration, Handhabungsnachweis und Negativtest] |
| Verfügbarkeit und Wiederherstellung | [Ausgewählte Wiederherstellung aus Sicherung durchführen und vereinbartes Zeit- und Qualitätsziel vergleichen] | [Übungsprotokoll, überprüfte Daten und Zielerreichung] |
| Integrität und Belastbarkeit | [Vorgesehene Änderungsprüfung oder Fehlerbehandlung testen, Auswirkungen auf Datenflüsse beobachten] | [Testfälle, zulässige Abweichung und Folgemaßnahme] |

## Wirksamkeit belegen

1. Ausgestaltung, erwartete Schutzwirkung und tatsächliche Ausführung getrennt beschreiben. Datenquelle, Prüfperiode, Vollständigkeit und Auswahl der Stichprobe festhalten.
2. Wählen Sie geeignete Fehler- oder Ausnahmefälle, um die Schutzwirkung unter abweichenden Bedingungen zu prüfen. Erfassen Sie beobachtete Ergebnisse, Belege und Grenzen der Beurteilung. Verwenden Sie für Nachweise nur erforderliche Daten und beschränken Sie Zugriff und Export.
3. Jede Abweichung mit betroffener Verarbeitung, Verantwortlichen, Maßnahme, Frist und Prüfauftrag für die Wirksamkeitskontrolle verbinden.

Freigabe [zuständige Rolle, Datum, erlaubte Ausnahme und nächste Prüfung]. Neue Systeme, Standorte, Rollen oder Bedrohungslagen lösen eine bedarfsgerechte Neubewertung aus.', 1),

('D3-PRIVACY-PROCESSOR-AGREEMENT', 'Guidance', 'Auftragsverarbeitung und Unterauftragsverarbeiter prüfen', 'GDPR',
 'Art. 4 Nr. 7, 8 und 10, Art. 28 und 29 DSGVO',
 '## Prüfumfang und Rollenklärung

[AVV-ID, Dienst, Rechtsträger beider Parteien, VVT-ID, Datenfluss, Ansprechpartner, Vertragsfassung und Frist] eintragen. Prüfen Sie anhand tatsächlicher Zwecke und Entscheidungsspielräume, welche Rolle jede Partei ausübt. Bewerten Sie Eignung, Schutzmaßnahmen und nachweisbare Zusicherungen des Anbieters passend zum Risiko. Arbeitsunterlage für die Vertragsprüfung und Freigabe verwenden.

| Prüfpunkte | Vertragsstelle, Beleg und Ergebnis |
| --- | --- |
| Beschreibung des Auftrags | [Gegenstand, Dauer, Art, Zweck, Datenarten, Betroffenengruppen, Pflichten und Rechte des Verantwortlichen] |
| Weisungen und Zugriff | [Weisungsweg einschließlich Transfers und versandfähiger Dokumentation, Zugriffsbeschränkung, Vertraulichkeit, Umgang mit problematischen Weisungen] |
| Schutz und Unterstützung | [Maßnahmen nach Art. 32, Unterstützung bei Betroffenenrechten und Pflichten nach Art. 32 bis 36, Meldeweg und Verantwortliche] |
| Kontrolle und Ende | [Auskünfte und Prüfungen, Nachweiskatalog, Wahl von Rückgabe oder Löschung und ggf. Rechtsgrund für weitere Speicherung] |
| Unterauftragsverarbeiter | [Besondere oder allgemeine schriftliche Genehmigung, Anbieterliste mit Rolle und Ort, Änderungsinformation, Gelegenheit zum Einspruch bei allgemeiner Genehmigung] |
| Weitergabekette | [Weitergabe der einschlägigen Pflichten, Ursprungsauftragsverarbeiter, Nachweise je Leistungsanteil und getrennte Prüfung von Drittlandbezug] |

## Freigabe, Betrieb und Ende

Vor Freigabe tatsächliche Leistungs-, Support- und Speicherorte gegen den Vertrag abgleichen. Verpflichtungen, TOM-Nachweise und offene Punkte im Lieferanten- oder Vertragsregister verknüpfen. Bei einem neuen Unterauftragsverarbeiter Änderung, eingegangene Information, zulässige Frist, Bewertung und Freigabe protokollieren. Beim Ende dokumentierte Weisung, Rückgabe oder Löschung, bestätigte Restaufbewahrung und Sperrung der Zugriffe nachvollziehen.', 1),

('D3-PRIVACY-TRANSFER-TIA', 'Guidance', 'Drittlandübermittlung und Transfer Impact Assessment dokumentieren', 'GDPR',
 'Art. 44 bis 49 DSGVO, anwendbare Instrumente, Entscheidungen und Behördenleitlinien in aktueller Fassung prüfen',
 '## Datenfluss und Kapitel-V-Prüfung

[Transfer-ID, VVT und AVV, Exporteur und Importeur mit Rollen, Daten, betroffene Personen, Empfänger, Zweck, Dauer und Zugriffsorte] erfassen. Speicherung, Verarbeitung, Fernzugriffe und Weiterübermittlungen je Beziehung überprüfen. Gründe nennen, warum die konkrete Konstellation unter Kapitel V fällt oder wie sie anderweitig eingeordnet wird.

| Entscheidungsweg | Dokumentation |
| --- | --- |
| Angemessenheitsbeschluss | [Aktuelle amtliche Fundstelle, sachlicher und räumlicher Geltungsbereich, konkrete Empfänger, Datum der Prüfung und Nachweis einschlägiger Voraussetzungen] |
| Geeignete Garantien | [Instrument, Verpflichtete, bei Standardvertragsklauseln Modul und Anlagen, wirksame Rechte und Nachweis des Abschlusses] |
| Wirksamkeit der Garantien | [Rechtsrahmen und einschlägige Praxis im Importland, Reichweite möglicher Zugriffe, Quellen, Rechtsbehelfe und verbleibende Unsicherheit] |
| Ergänzende Maßnahmen | [Technische, vertragliche und organisatorische Maßnahmen, praktische Schutzwirkung, Tests, Durchsetzung und offene Risiken] |
| Ausnahme im Einzelfall | [Genaue Voraussetzung von Art. 49, Umfang, Notwendigkeit und dokumentierte Freigabe. Wiederkehrende Transfers regulär über ein geeignetes Instrument ausgestalten.] |

## Entscheidung und Kontrolle

Beurteilen Sie Datenform, Zugriffsmöglichkeiten und wirksame Schutzmaßnahmen anhand des konkreten Betriebs. Für Verschlüsselung beispielsweise dokumentieren, wer Schlüssel kontrolliert, ob der Importeur Klartext verarbeitet und welcher Test die Schutzannahme prüft. Falls notwendige Garantien als unwirksam bewertet werden, alternative Verarbeitung, zusätzliche Maßnahmen, Aussetzung oder Beendigung in der Entscheidung festhalten. Überwachen Sie Änderungen an Instrumenten, Rechtslage, Standorten und Unteraufträgen. [Verantwortliche Rollen, geprüfte Quellen, Freigabe, Auflagen und Wiedervorlage] erfassen.', 1),

('D3-PRIVACY-RETENTION', 'Procedure', 'Aufbewahrung, Löschung und Prüfnachweise steuern', 'GDPR',
 'Art. 5 Abs. 1 Buchst. e und Abs. 2 sowie Art. 17 und 18 DSGVO',
 '## Regeln je Datenbestand

Für jede Verarbeitung [VVT-ID, Datenkategorie, Zweck, System und Kopien, Datenverantwortung, Fristbeginn, Löschzeitpunkt und Regelquelle] erfassen. Prüfen Sie anwendbare Aufbewahrung und begründen Sie befristete Ausnahmen. Bei Bedarf werden Verarbeitung, Zugriff und Nutzung eingeschränkt. Fristbeginn und Fristende so formulieren, dass die zuständige Rolle den konkreten Löschfall bestimmen kann.

| Speicherort | Verfahren und Beleg |
| --- | --- |
| Produktivsystem | [Automatischer oder manueller Löschlauf, Regelversion, Prüfstichprobe und Fehlerbearbeitung] |
| Export und Zwischenspeicher | [Ablage, Verfallsregel, Zugriff, verantwortliche Stelle und Nachweis] |
| Kopien beim Auftragsverarbeiter | [Dokumentierte Weisung, Rückmeldung und Unterauftragskette] |
| Datensicherung und Wiederherstellung | [Rotation, Zugriffsschutz, kontrollierte Ausnahmen, erneute Löschprüfung nach Wiederherstellung] |
| Befristete Ausnahme | [Rechtsgrund und konkreter Umfang, Entscheidung, Sperrmaßnahmen, Ende oder Neubewertung] |

## Durchführen und testen

1. Fachbereich bestätigt Zweck und Datenklassen. Datenschutz und Recht prüfen Quellen und Ausnahmen. Betrieb setzt Löschregeln um und meldet Fehlläufe.
2. Prüfen Sie pro System einen fälligen Fall, einen Fall mit noch laufender Frist und eine genehmigte Ausnahme. Erfassen Sie erwartetes und tatsächliches Ergebnis, Regelversion, Datum und Beleg. Für Anonymisierung die verbleibende Identifizierbarkeit bewerten.
3. Verschieben oder Löschen nach den freigegebenen Regeln ausführen. Art. 17 und 18 bei Einzelfällen getrennt prüfen. Nachweise ohne unnötige Kopien gelöschter personenbezogener Inhalte sichern.

Abweichungen [Umfang, Frist, Zuständigkeit und Nachtest]. Wiedervorlage bei Änderungen an Zweck, System, Datenempfängern oder verbindlichen Aufbewahrungsregeln.', 1),

('D3-PRIVACY-BY-DESIGN', 'WorkInstruction', 'Datenschutz durch Technikgestaltung und Voreinstellungen abnehmen', 'GDPR',
 'Art. 5, Art. 24 und 25 DSGVO, gegebenenfalls Art. 35 und 36',
 '## Änderungs- und Freigabeblatt

[Projekt, Änderung, VVT-ID, Version, betroffene Datenflüsse, Releasebesitzer und gewünschter Einführungstermin] erfassen. Datenschutzanforderungen bereits bei Auswahl der Mittel und anschließend im Betrieb berücksichtigen. Der Fachbereich benennt Zwecke und notwendige Daten. Entwicklung und Betrieb beschreiben Umsetzung und Tests. Datenschutz prüft die Bewertung und referenziert Stellungnahmen. Die entscheidungsbefugte Rolle dokumentiert Freigabe und Auflagen.

| Prüffeld | Geprüfte Erwartung und Beleg |
| --- | --- |
| Minimale Datenerhebung | [Pflichtfelder je Zweck, freiwillige und deaktivierte Felder, Regressionstest] |
| Standardzugriff und Sichtbarkeit | [Minimale Rollenrechte, standardmäßig vorgesehener Empfängerkreis, Test mit neuer Rolle und unzulässigem Zugriff] |
| Speicherung und Export | [Voreinstellungen für Dauer, Export und Kopien, Löschtest einschließlich Ausnahmefall] |
| Verarbeitung ohne aktive Auswahl | [Wirksame Werkseinstellungen, Freigaben und Nachweis anhand eines neu angelegten Kontos] |
| Information und Rechte | [Version der Information, Anlaufstelle, Such- oder Exporttest und Bearbeitung eines fiktiven Anliegens] |
| Weitere Bewertungen | [DSFA-Schwellenprüfung und ggf. Abschluss, AVV, Drittlandbezug und zugehörige Freigaben] |

## Freigabe und Wiederholung

Ordnen Sie Tests den Risiken aus Sicht betroffener Personen zu. Begründen Sie die Auswahl von technischen und organisatorischen Maßnahmen unter Berücksichtigung von Stand der Technik, Aufwand und konkreter Verarbeitung. Prüfen Sie neue Benutzer- und Systemrollen, Standardprofile, Fehlkonfiguration und Wechsel zwischen Mandanten, sofern einschlägig. Freigabeentscheid [Version, bestandenes Prüfprogramm, offene Abweichungen, Befristung und zuständige Rolle]. Bei Änderungen an Standardwerten, Zugriffen, Umfang oder Datenwegen Prüfungen erneut aufrufen.', 1),

('D3-PRIVACY-TRANSPARENCY', 'Guidance', 'Datenschutzinformationen erstellen und auf Aktualität prüfen', 'GDPR',
 'Art. 12 bis 14 DSGVO, bei Zweckänderung insbesondere Art. 13 Abs. 3 und Art. 14 Abs. 4',
 '## Information je Verarbeitung gestalten

[VVT-ID, Rechtsträger, Zielgruppe, Erhebungsweg und Version der Information] erfassen. Bei direkter Erhebung den Informationsschritt beim Erheben einplanen. Bei indirekter Erhebung die innerhalb der gesetzlichen Grenzen maßgebliche Frist je Fall bestimmen und Erstkontakt oder erste Offenlegung berücksichtigen. Ausnahmen nur bei belegten Voraussetzungen und mit dokumentierter Entscheidung erfassen. Stellen Sie sicher, dass die Zielgruppe die Information leicht finden und verstehen kann.

| Baustein | Zu prüfen und auszufüllen |
| --- | --- |
| Kontakte | [Verantwortliche Stelle, Vertreter und Datenschutzbeauftragter, soweit einschlägig] |
| Zwecke und Grundlagen | [Zweck je Verarbeitung und zugeordnete Grundlage, bei Art. 6 Abs. 1 Buchst. f das verfolgte berechtigte Interesse] |
| Datenherkunft und Bereitstellung | [Bei indirekter Erhebung Datenkategorien und Quelle. Bei direkter Erhebung gegebenenfalls Pflicht zur Bereitstellung und mögliche Folgen.] |
| Empfänger und Übermittlung | [Empfänger oder Kategorien, Drittlandbezug, einschlägiges Instrument und Zugang zu einschlägigen Garantien] |
| Speicherung und Rechte | [Speicherdauer oder Kriterien, einschlägige Rechte, Widerruf, Aufsicht und Beschwerdemöglichkeit] |
| Entscheidungen und Änderung | [Gegebenenfalls automatisierte Entscheidungen einschließlich sinnvoller Informationen zur Logik und möglichen Folgen. Vor neuer Zweckverfolgung Informationsbedarf prüfen.] |

## Veröffentlichung und Kontrolle

Die Fachstelle gleicht Angaben mit dem aktuellen Datenfluss ab. Prüfen Sie die tatsächliche Einblendung oder Zustellung anhand eines Testfalls. Ermitteln Sie bei mehreren Kanälen, ob Personen jeweils dieselbe wirksame Version erhalten. Freigabe [Fassung, Kanal, Zeitpunkt, Rolle und Beleg]. Alte Informationen, Auslieferungsnachweise und Änderungsgründe in der vorgesehenen Ablage referenzieren.', 1)
ON CONFLICT(Id) DO NOTHING;

INSERT INTO DesktopTemplateTopics (TemplateId, TopicId) VALUES
    ('D3-PRIVACY-VVT-CONTROLLER', 'PRIVACY'),
    ('D3-PRIVACY-VVT-PROCESSOR', 'PRIVACY'),
    ('D3-PRIVACY-DSFA-SCREENING', 'PRIVACY'),
    ('D3-PRIVACY-DSFA-FULL', 'PRIVACY'),
    ('D3-PRIVACY-RIGHTS', 'PRIVACY'),
    ('D3-PRIVACY-INCIDENT-RECORD', 'PRIVACY'),
    ('D3-PRIVACY-INCIDENT-ADDENDUM', 'PRIVACY'),
    ('D3-PRIVACY-TOM-TEST', 'PRIVACY'),
    ('D3-PRIVACY-PROCESSOR-AGREEMENT', 'PRIVACY'),
    ('D3-PRIVACY-TRANSFER-TIA', 'PRIVACY'),
    ('D3-PRIVACY-RETENTION', 'PRIVACY'),
    ('D3-PRIVACY-BY-DESIGN', 'PRIVACY'),
    ('D3-PRIVACY-TRANSPARENCY', 'PRIVACY')
ON CONFLICT DO NOTHING;
