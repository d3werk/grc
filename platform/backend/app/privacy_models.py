import re
from datetime import datetime, timedelta

from fastapi import HTTPException


PRIVACY_FIELDS = {
    "privacy_request": (
        ("request_type", "Art des Betroffenenrechts", "select"),
        ("case_reference", "Pseudonyme oder interne Fallreferenz", "text"),
        ("received_on", "Eingang am", "date"),
        ("due_on", "Geprüfte Antwortfrist", "date"),
        ("extension_notified_on", "Fristverlängerung mitgeteilt am", "date"),
        ("deadline_note", "Berechnung oder Verlängerung der Frist", "textarea"),
        ("identity_check", "Stand der Identitätsprüfung", "select"),
        ("request_scope", "Gegenstand und betroffene Verarbeitung", "textarea"),
        ("decision", "Ergebnis der Bearbeitung", "select"),
        ("decision_rationale", "Entscheidung und Begründung", "textarea"),
        ("responded_on", "Antwort übermittelt am", "date"),
        ("response_reference", "Interne Fundstelle zum Schriftwechsel", "text"),
        ("closed_on", "Abgeschlossen am", "date"),
    ),
    "privacy_incident": (
        ("case_reference", "Interne Vorfallreferenz", "text"),
        ("responsibility_role", "Rolle bei der betroffenen Verarbeitung", "select"),
        ("breach_assessment", "Beurteilung der Datenschutzverletzung", "select"),
        ("aware_at", "Kenntniszeitpunkt im ISO-Format mit Zeitzone", "text"),
        ("impact", "Betroffene Personen, Daten und mögliche Folgen", "textarea"),
        ("risk_level", "Fachliche Einschätzung des Risikos", "select"),
        ("containment", "Sofortmaßnahmen und Begrenzung der Folgen", "textarea"),
        ("authority_decision", "Entscheidung zur Meldung an die Aufsicht", "select"),
        ("authority_due_at", "Berechnete Meldefrist im ISO-Format mit Zeitzone", "text"),
        ("authority_notified_at", "Aufsicht informiert im ISO-Format mit Zeitzone", "text"),
        ("authority_delay_rationale", "Begründung einer verspäteten Aufsichtsmeldung", "textarea"),
        ("subjects_decision", "Entscheidung zur Benachrichtigung Betroffener", "select"),
        ("subjects_exception", "Ausnahme von der Benachrichtigung bei hohem Risiko", "select"),
        ("subjects_notified_at", "Betroffene informiert im ISO-Format mit Zeitzone", "text"),
        ("controller_decision", "Entscheidung zur Meldung an den Verantwortlichen", "select"),
        ("controller_notified_at", "Verantwortlichen informiert im ISO-Format mit Zeitzone", "text"),
        ("notification_rationale", "Begründung, Zuständigkeit und etwaige Verzögerung", "textarea"),
        ("closure_note", "Abschlussbewertung und Folgemaßnahmen", "textarea"),
    ),
    "privacy_processor": (
        ("controller_name", "Verantwortlicher", "text"),
        ("processor_name", "Auftragsverarbeiter", "text"),
        ("agreement_reference", "Fundstelle und Fassung des AVV", "text"),
        ("effective_on", "Vereinbarung wirksam ab", "date"),
        ("review_due", "Nächste Überprüfung", "date"),
        ("processing_scope", "Gegenstand, Zweck, Dauer und Datenkategorien", "textarea"),
        ("instructions", "Weisungsweg und Vertraulichkeit", "textarea"),
        ("subprocessors", "Unterauftragsverarbeitung und Genehmigungsweg", "textarea"),
        ("security_verification", "TOM, Prüfung und Unterstützungsleistungen", "textarea"),
        ("return_or_deletion", "Rückgabe und Löschung nach Vertragsende", "textarea"),
    ),
    "privacy_transfer": (
        ("destination_country", "Drittland oder internationale Organisation", "text"),
        ("recipient", "Empfänger und Rolle", "text"),
        ("data_categories", "Datenkategorien und betroffene Personengruppen", "textarea"),
        ("transfer_purpose", "Zweck, Übermittlungsweg und Weitergabe", "textarea"),
        ("transfer_basis", "Instrument oder Ausnahmetatbestand", "select"),
        ("basis_reference", "Fundstelle und Reichweite des Instruments", "text"),
        ("safeguards", "Garantien und ergänzende Maßnahmen", "textarea"),
        ("assessment", "Prüfung der Übermittlung und dokumentierte Entscheidung", "textarea"),
        ("assessment_on", "Geprüft am", "date"),
        ("review_due", "Nächste Überprüfung", "date"),
    ),
    "privacy_retention": (
        ("data_category", "Daten- oder Unterlagenkategorie", "text"),
        ("retention_basis", "Begründung und Fundstelle der Aufbewahrung", "textarea"),
        ("retention_trigger", "Fristauslöser", "text"),
        ("retention_period", "Frist und Berechnung", "text"),
        ("disposal_method", "Löschung, Rückgabe oder Anonymisierung", "textarea"),
        ("exception_handling", "Ausnahmen, Sperren und Freigabeweg", "textarea"),
        ("execution_reference", "Nachweis des letzten Löschlaufs oder der Stichprobe", "text"),
        ("last_executed_on", "Zuletzt ausgeführt oder geprüft am", "date"),
        ("review_due", "Nächste Überprüfung", "date"),
    ),
}

_NOTICE_OPTIONS = ("Offen", "Erforderlich", "Nicht erforderlich")
_BREACH_CONFIRMED = "Datenschutzverletzung festgestellt"
_NO_BREACH = "Keine Datenschutzverletzung"
PRIVACY_OPTIONS = {
    "privacy_request": {
        "request_type": (
            "Auskunft", "Berichtigung", "Löschung", "Einschränkung", "Datenübertragbarkeit",
            "Widerspruch", "Automatisierte Entscheidung", "Widerruf", "Sonstiges",
        ),
        "identity_check": ("Offen", "Ausreichend verifiziert", "Zusätzliche Angaben nötig", "Entfällt begründet"),
        "decision": ("Erfüllt", "Teilweise erfüllt", "Abgelehnt", "Zurückgezogen", "Anderweitig abgeschlossen"),
    },
    "privacy_incident": {
        "responsibility_role": ("Verantwortlicher", "Auftragsverarbeiter"),
        "breach_assessment": ("Offen", _BREACH_CONFIRMED, _NO_BREACH),
        "risk_level": ("Offen", "Voraussichtlich kein Risiko", "Risiko", "Hohes Risiko"),
        "authority_decision": _NOTICE_OPTIONS,
        "subjects_decision": _NOTICE_OPTIONS,
        "subjects_exception": ("Wirksame Schutzmaßnahmen", "Hohes Risiko nachträglich abgewendet"),
        "controller_decision": _NOTICE_OPTIONS,
    },
    "privacy_transfer": {
        "transfer_basis": (
            "Angemessenheitsbeschluss", "Standardvertragsklauseln", "Verbindliche interne Datenschutzvorschriften",
            "Andere geeignete Garantien", "Geprüfte Ausnahme", "Weitere Grundlage",
        ),
    },
}

_TIMESTAMP_LABELS = {
    "aware_at": "Kenntniszeitpunkt",
    "authority_due_at": "Meldefrist",
    "authority_notified_at": "Meldezeitpunkt an die Aufsicht",
    "subjects_notified_at": "Benachrichtigungszeitpunkt der Betroffenen",
    "controller_notified_at": "Meldezeitpunkt an den Verantwortlichen",
}
_TIMESTAMP = re.compile(
    r"\d{4}-\d{2}-\d{2}T\d{2}:[0-5]\d(?::[0-5]\d)?(?:Z|[+-](?:[01]\d|2[0-3]):[0-5]\d)",
    re.ASCII,
)


def _validate_request(attributes: dict[str, str], status: str, owner: str) -> None:
    if status in {"active", "in_review", "completed"} and (
        not owner.strip() or not all(attributes.get(key) for key in ("request_type", "received_on", "due_on"))
    ):
        raise HTTPException(422, "Erfassen Sie Verantwortung, Art des Betroffenenrechts, Eingang und geprüfte Antwortfrist.")
    if status == "completed" and not all(
        attributes.get(key, "").strip() for key in ("decision", "decision_rationale", "closed_on")
    ):
        raise HTTPException(422, "Dokumentieren Sie Ergebnis, Begründung und Datum des Abschlusses.")
    if status == "completed" and attributes.get("decision") != "Zurückgezogen" and not attributes.get("responded_on"):
        raise HTTPException(422, "Halten Sie fest, wann die Antwort an die betroffene Person übermittelt wurde.")

    received_at = attributes.get("received_on")
    if received_at and any(
        value < received_at for key in ("due_on", "extension_notified_on", "responded_on", "closed_on")
        if (value := attributes.get(key))
    ):
        raise HTTPException(422, "Frist, Antwort und Abschluss dürfen zeitlich nicht vor dem Eingang liegen.")
    if attributes.get("extension_notified_on") and not attributes.get("deadline_note", "").strip():
        raise HTTPException(422, "Begründen Sie die mitgeteilte Fristverlängerung.")
    if (responded_at := attributes.get("responded_on")) and (closed_at := attributes.get("closed_on")) and closed_at < responded_at:
        raise HTTPException(422, "Der Abschluss kann frühestens am Tag der Übermittlung der Antwort liegen.")


def _incident_timestamps(attributes: dict[str, str]) -> dict[str, datetime]:
    timestamps = {}
    for key, label in _TIMESTAMP_LABELS.items():
        if not (value := attributes.get(key)):
            continue
        try:
            if _TIMESTAMP.fullmatch(value) and not value.endswith("-00:00"):
                stamp = datetime.fromisoformat(value)
                if abs(stamp.utcoffset()) <= timedelta(hours=14):
                    timestamps[key] = stamp
                    continue
        except ValueError:
            pass
        raise HTTPException(422, f"{label} benötigt ein Datum mit Uhrzeit und Zeitzone im ISO-Format, etwa 2026-03-05T14:30+01:00.")
    return timestamps


def _validate_incident(attributes: dict[str, str], status: str, owner: str) -> None:
    times = _incident_timestamps(attributes)
    if "aware_at" in times and any(value < times["aware_at"] for key, value in times.items() if key != "aware_at"):
        raise HTTPException(422, "Melde- und Benachrichtigungszeitpunkte sowie die Frist dürfen nicht vor der Kenntnis liegen.")
    role = attributes.get("responsibility_role")
    assessment = attributes.get("breach_assessment", "Offen")
    if role == "Verantwortlicher" and assessment != _NO_BREACH and (aware_at := times.get("aware_at")):
        authority_due_at = times.get("authority_due_at")
        authority_notified_at = times.get("authority_notified_at")
        rule_time = timedelta(hours=72)
        if authority_due_at is not None and authority_due_at - aware_at > rule_time:
            raise HTTPException(422, "Die Aufsichtsmeldefrist darf höchstens 72 Stunden nach Kenntnis angesetzt werden.")
        if (status == "completed" and authority_notified_at is not None
            and authority_notified_at - aware_at > rule_time and not attributes.get("authority_delay_rationale", "").strip()
        ):
            raise HTTPException(422, "Begründen Sie die verspätete Meldung an die Aufsicht.")
    if status in {"active", "in_review", "completed"} and (
        not owner.strip() or not role or (assessment != _NO_BREACH and "aware_at" not in times)
    ):
        raise HTTPException(422, "Erfassen Sie Zuständigkeit, Datenschutzrolle und Kenntniszeitpunkt des Vorfalls.")
    if status != "completed":
        return
    if assessment not in {_BREACH_CONFIRMED, _NO_BREACH}:
        raise HTTPException(422, "Halten Sie vor dem Abschluss fest, ob eine Datenschutzverletzung festgestellt wurde.")
    if not all(attributes.get(key, "").strip() for key in ("notification_rationale", "closure_note")):
        raise HTTPException(422, "Dokumentieren Sie die Begründung der Einstufung und die Abschlussbewertung des Vorfalls.")
    if assessment == _NO_BREACH:
        return
    if attributes.get("risk_level", "Offen") == "Offen":
        raise HTTPException(422, "Dokumentieren Sie die Risikoeinschätzung der Datenschutzverletzung.")
    if role == "Auftragsverarbeiter":
        if attributes.get("controller_decision") != "Erforderlich" or "controller_notified_at" not in times:
            raise HTTPException(422, "Dokumentieren Sie die erfolgte Meldung der Datenschutzverletzung an den Verantwortlichen.")
        return
    for recipient in ("authority", "subjects"):
        decision = attributes.get(f"{recipient}_decision", "Offen")
        if decision == "Offen" or (decision == "Erforderlich" and f"{recipient}_notified_at" not in times):
            raise HTTPException(422, "Dokumentieren Sie Entscheidungen und Zeitpunkte der für Ihre Rolle erforderlichen Meldungen.")
    risk = attributes.get("risk_level")
    if risk in {"Risiko", "Hohes Risiko"} and attributes.get("authority_decision") != "Erforderlich":
        raise HTTPException(422, "Bei festgestelltem Risiko ist die Meldung an die Aufsicht zu dokumentieren.")
    if (risk == "Hohes Risiko" and attributes.get("subjects_decision") == "Nicht erforderlich"
        and not attributes.get("subjects_exception")
    ):
        raise HTTPException(422, "Erfassen Sie bei hohem Risiko die Ausnahme oder die erfolgte Benachrichtigung.")


_REQUIRED_ACTIVE = {
    "privacy_processor": (
        ("controller_name", "processor_name", "agreement_reference", "processing_scope"),
        "Erfassen Sie Verantwortung, beide Parteien, die Vertragsfundstelle und den Umfang der Auftragsverarbeitung.",
    ),
    "privacy_transfer": (
        ("destination_country", "recipient", "transfer_basis", "basis_reference", "assessment", "assessment_on"),
        "Erfassen Sie Verantwortung, Ziel, Empfänger, Instrument, Fundstelle und datierte Prüfentscheidung.",
    ),
    "privacy_retention": (
        ("data_category", "retention_basis", "retention_trigger", "retention_period", "disposal_method"),
        "Erfassen Sie Verantwortung, Datenkategorie, Aufbewahrungsgrund, Fristauslöser, Frist und Löschverfahren.",
    ),
}


def validate_privacy(kind: str, attributes: dict[str, str], status: str, owner: str) -> None:
    if kind == "privacy_request":
        _validate_request(attributes, status, owner)
    elif kind == "privacy_incident":
        _validate_incident(attributes, status, owner)
    elif status == "active":
        required, message = _REQUIRED_ACTIVE[kind]
        if not owner.strip() or any(not attributes.get(key, "").strip() for key in required):
            raise HTTPException(422, message)
