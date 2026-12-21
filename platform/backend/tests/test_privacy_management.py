from datetime import UTC, datetime, timedelta

import pytest

from test_platform_flow import PASSWORD, create_tenant, platform, request


pytestmark = pytest.mark.integration
SCOPE = "Synthetischer Datenschutz"


def _entry(client, auth, kind, title, *, expected=201, **values):
    return request(client, "POST", "/catalog", expected, headers=auth, json={
        "kind": kind, "title": title, "scope": SCOPE, **values,
    }).json()


def _link(client, auth, kind, from_id, to_id, expected=201):
    return request(client, "POST", "/links", expected, headers=auth, json={
        "kind": kind, "from_id": from_id, "to_id": to_id, "rationale": "Synthetischer Datenschutzbezug.",
    }).json()


def test_privacy_registers_reuse_vvt_control_and_supplier_with_scope_isolation(platform):
    client, token = platform
    admin = create_tenant(client, token)
    outsider = create_tenant(client, token)
    data = {
        "privacy_request": {"request_type": "Auskunft", "received_on": "2026-03-04", "due_on": "2026-04-04"},
        "privacy_incident": {"responsibility_role": "Verantwortlicher", "aware_at": "2026-03-04T08:30+01:00"},
        "privacy_processor": {
            "controller_name": "Synthetische Stelle", "processor_name": "Synthetischer Dienstleister",
            "agreement_reference": "AVV-Test, Fassung 2", "processing_scope": "Technischer Betrieb des Testregisters.",
        },
        "privacy_transfer": {
            "destination_country": "Synthetisches Prüfland", "recipient": "Synthetischer Empfänger",
            "transfer_basis": "Andere geeignete Garantien", "basis_reference": "Fiktiver Bezug A",
            "assessment": "Synthetischer Prüffall für das Register.", "assessment_on": "2026-03-01",
        },
        "privacy_retention": {
            "data_category": "Synthetische Kontodaten", "retention_basis": "Fiktive interne Zweckprüfung.",
            "retention_trigger": "Ende des Testverfahrens", "retention_period": "30 Tage nach dokumentiertem Abschluss",
            "disposal_method": "Automatischer Löschlauf mit protokollierter Stichprobe.",
        },
    }
    activity = _entry(client, admin, "processing_activity", "Synthetische Verarbeitung")
    control = _entry(client, admin, "control", "Synthetische technische Maßnahme")
    supplier = _entry(client, admin, "supplier", "Synthetischer Auftragsverarbeiter")
    kinds = {kind["kind"]: kind for kind in request(client, "GET", "/catalog/kinds", 200, headers=admin).json()}
    records = {}
    for kind, attrs in data.items():
        assert attrs.keys() <= {field["key"] for field in kinds[kind]["attribute_fields"]}
        entry = _entry(client, admin, kind, "Synthetischer Datenschutzdatensatz", status="active",
                       owner="Datenschutzkoordination", attributes=attrs)
        records[kind] = entry
        assert entry["attributes"] == attrs
        _link(client, admin, f"{kind}_processing", entry["id"], activity["id"])
        request(client, "GET", f"/catalog/{entry['id']}", 404, headers=outsider)
        assert request(client, "GET", "/catalog", 200, headers=outsider, params={"kind": kind}).json() == []

    processor = records["privacy_processor"]
    incident = records["privacy_incident"]
    _link(client, admin, "privacy_processor_supplier", processor["id"], supplier["id"])
    _link(client, admin, "privacy_incident_control", incident["id"], control["id"])
    _link(client, admin, "privacy_incident_control", incident["id"], supplier["id"], expected=422)
    _link(client, outsider, "privacy_incident_control", incident["id"], control["id"], expected=404)
    _link(client, admin, "privacy_incident_control", incident["id"], control["id"], expected=409)

    privacy_report = request(client, "GET", "/reports/privacy", 200, headers=admin, params={"scope": SCOPE}).json()
    assert {row["kind"] for row in privacy_report["activities"][0]["relations"]} == {
        "privacy_processor", "privacy_retention", "privacy_transfer",
    }

    evidence = request(client, "POST", "/evidence", 201, headers=admin, json={
        "title": "Synthetischer Referenzbeleg", "origin": "Testablage", "scope": SCOPE,
        "url": "https://example.invalid/synthetischer-referenzbeleg",
    }).json()
    request(client, "POST", f"/evidence/{evidence['id']}/links", 200, headers=admin, json={"record_id": incident["id"]})
    request(client, "POST", f"/evidence/{evidence['id']}/links", 200, headers=admin, json={"record_id": activity["id"]})
    request(client, "POST", f"/evidence/{evidence['id']}/links", 404, headers=outsider, json={"record_id": incident["id"]})

    advisor = request(client, "POST", "/members", 201, headers=admin, json={
        "email": "datenschutz-test@example.test", "password": PASSWORD, "role": "advisor",
    }).json()
    request(client, "POST", "/advisor-mandates", 201, headers=admin, json={
        "advisor_id": advisor["id"], "scope": "Nur Prüfumgebung",
        "permissions": ["records.read", "records.write"], "expires_at": (datetime.now(UTC) + timedelta(days=1)).isoformat(),
    })
    profile = request(client, "GET", "/auth/me", 200, headers=admin).json()
    session = request(client, "POST", "/auth/login", 200, json={
        "tenant_slug": profile["tenant_slug"], "email": "datenschutz-test@example.test", "password": PASSWORD,
    }).json()
    restricted = {"Authorization": f"Bearer {session['access_token']}"}
    request(client, "GET", f"/catalog/{incident['id']}", 404, headers=restricted)
    own_control = _entry(client, admin, "control", "Prüfumgebung", scope="Nur Prüfumgebung")
    _link(client, restricted, "privacy_incident_control", incident["id"], own_control["id"], expected=404)
    request(client, "POST", f"/evidence/{evidence['id']}/links", 422, headers=admin, json={"record_id": own_control["id"]})


def test_dpia_extend_legacy_attributes_and_link_to_processing_and_measures(platform):
    client, token = platform
    admin = create_tenant(client, token)
    legacy = {"screening_reason": "Erweiterte Prüfung erforderlich", "review_result": "Weiter beobachten"}
    dpia = _entry(client, admin, "dpia", "Prüfung einer synthetischen Verarbeitung", attributes=legacy)
    assert dpia["attributes"] == legacy
    additional = {
        "review_due": "2027-03-15",
        "residual_risk": "Mittel",
        "dpo_opinion": "Synthetische Prüfung der Schutzmaßnahmen.",
    }
    dpia = request(client, "PUT", f"/catalog/{dpia['id']}", 200, headers=admin, json={
        "expected_version": dpia["version"], "attributes": legacy | additional,
    }).json()
    assert dpia["attributes"] == legacy | additional
    activity = _entry(client, admin, "processing_activity", "Verarbeitung im Auftrag", attributes={
        "processing_role": "Auftragsverarbeiter", "processing_categories": "Archivierung",
    })
    measure = _entry(client, admin, "measure", "Kontrollen der Archivierung prüfen")
    _link(client, admin, "dpia_processing_activity", dpia["id"], activity["id"])
    _link(client, admin, "dpia_measure", dpia["id"], measure["id"])


def test_request_closure_requires_decision_and_valid_chronology(platform):
    client, token = platform
    admin = create_tenant(client, token)
    fields = {"request_type": "Auskunft", "received_on": "2026-03-04", "due_on": "2026-04-04"}
    _entry(client, admin, "privacy_request", "Frist vor Eingang", status="active", expected=422,
           owner="Datenschutz", attributes=fields | {"due_on": "2026-03-03"})
    subject_request = _entry(client, admin, "privacy_request", "Anfrage REQ-01", status="in_review",
                             owner="Datenschutz", attributes=fields)
    path = f"/catalog/{subject_request['id']}"
    close = {"status": "completed", "expected_version": subject_request["version"]}
    request(client, "PUT", path, 422, headers=admin, json=close)
    request(client, "PUT", path, 422, headers=admin, json=close | {
        "attributes": fields | {"decision": "Erfüllt", "decision_rationale": "Antwort wurde erstellt.", "closed_on": "2026-03-07"},
    })
    completed = request(client, "PUT", path, 200, headers=admin, json=close | {
        "attributes": fields | {
            "decision": "Erfüllt", "decision_rationale": "Synthetische Prüfung vollständig.",
            "responded_on": "2026-03-06", "closed_on": "2026-03-07",
        },
    }).json()
    assert completed["status"] == "completed"
    assert completed["attributes"]["responded_on"] == "2026-03-06"


def test_incident_timestamps_and_role_specific_notification_decisions(platform):
    client, token = platform
    admin = create_tenant(client, token)
    fields = {
        "responsibility_role": "Verantwortlicher", "aware_at": "2026-03-05T13:00Z",
        "breach_assessment": "Datenschutzverletzung festgestellt",
        "risk_level": "Risiko", "authority_decision": "Erforderlich", "subjects_decision": "Nicht erforderlich",
        "notification_rationale": "Synthetischer Bewertungsvermerk.",
        "closure_note": "Synthetischen Vorfall bearbeitet.",
    }
    _entry(client, admin, "privacy_incident", "Fehlende Zeitzone", expected=422,
           attributes=fields | {"aware_at": "2026-03-05T13:00"})
    _entry(client, admin, "privacy_incident", "Meldung vor Kenntnis", expected=422,
           attributes=fields | {"authority_notified_at": "2026-03-05T13:45+01:00"})
    incident = _entry(client, admin, "privacy_incident", "Vorfall IR-01", status="active",
                      owner="Datenschutz", attributes=fields)
    path = f"/catalog/{incident['id']}"
    close = {"status": "completed", "expected_version": incident["version"]}
    request(client, "PUT", path, 422, headers=admin, json=close)
    completed = request(client, "PUT", path, 200, headers=admin, json=close | {
        "attributes": fields | {"authority_notified_at": "2026-03-05T14:45+01:00"},
    }).json()
    assert completed["status"] == "completed"
    assert completed["attributes"]["authority_notified_at"] == "2026-03-05T14:45+01:00"

    dst_fields = fields | {"aware_at": "2026-03-27T09:00+01:00", "authority_due_at": "2026-03-30T10:00+02:00"}
    _entry(client, admin, "privacy_incident", "Meldefrist nach 72 Stunden", expected=422,
           attributes=dst_fields | {"authority_due_at": "2026-03-30T10:01+02:00"})
    late_fields = dst_fields | {"authority_notified_at": "2026-03-30T10:01+02:00"}
    _entry(client, admin, "privacy_incident", "Verspätet ohne Begründung", expected=422,
           owner="Datenschutz", status="completed", attributes=late_fields)
    _entry(client, admin, "privacy_incident", "Verspätet mit Begründung", owner="Datenschutz", status="completed",
           attributes=late_fields | {"authority_delay_rationale": "Der Übermittlungsnachweis wurde verspätet bestätigt."})


def test_processor_must_notify_controller_for_a_confirmed_breach_even_without_expected_risk(platform):
    client, token = platform
    admin = create_tenant(client, token)
    close = {"owner": "Datenschutz", "status": "completed"}
    common = {
        "responsibility_role": "Auftragsverarbeiter",
        "notification_rationale": "Bewertung des synthetischen Testfalls liegt vor.",
        "closure_note": "Bearbeitung wurde abgeschlossen.",
    }
    breach = common | {
        "breach_assessment": "Datenschutzverletzung festgestellt",
        "aware_at": "2026-03-05T13:00Z",
        "risk_level": "Voraussichtlich kein Risiko",
    }
    _entry(client, admin, "privacy_incident", "Meldung als entbehrlich eingestuft", expected=422, **close,
           attributes=breach | {"controller_decision": "Nicht erforderlich"})
    _entry(client, admin, "privacy_incident", "Meldung nur geplant", expected=422, **close,
           attributes=breach | {"controller_decision": "Erforderlich"})
    _entry(client, admin, "privacy_incident", "Meldung dokumentiert", **close, attributes=breach | {
        "controller_decision": "Erforderlich", "controller_notified_at": "2026-03-05T14:15+01:00",
    })
    _entry(client, admin, "privacy_incident", "Einstufung noch offen", expected=422, **close,
           attributes=breach | {"breach_assessment": "Offen"})
    _entry(client, admin, "privacy_incident", "Verdacht ausgeräumt", **close,
           attributes=common | {"breach_assessment": "Keine Datenschutzverletzung"})
    _entry(client, admin, "privacy_incident", "Verdacht ohne Begründung", expected=422, **close,
           attributes=common | {"breach_assessment": "Keine Datenschutzverletzung", "notification_rationale": ""})
