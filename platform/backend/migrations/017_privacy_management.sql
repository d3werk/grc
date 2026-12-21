ALTER TABLE catalog_records DROP CONSTRAINT catalog_records_kind_check;
ALTER TABLE catalog_records ADD CONSTRAINT catalog_records_kind_check CHECK (kind IN (
    'org_unit', 'asset', 'it_service', 'business_process', 'risk', 'control', 'measure',
    'framework_version', 'requirement', 'processing_activity', 'supplier', 'dpia',
    'audit_subject', 'audit_engagement', 'audit_test', 'audit_finding',
    'resilience_service', 'resilience_scenario', 'continuity_bia', 'continuity_plan', 'continuity_exercise',
    'ai_system', 'contract',
    'privacy_request', 'privacy_incident', 'privacy_processor', 'privacy_transfer', 'privacy_retention'
));

ALTER TABLE catalog_dpias ADD COLUMN details jsonb NOT NULL DEFAULT '{}'::jsonb
    CHECK (jsonb_typeof(details) = 'object');
GRANT UPDATE (details) ON catalog_dpias TO grc_runtime;

INSERT INTO catalog_link_types (kind, from_kind, to_kind, label) VALUES
    ('privacy_request_processing', 'privacy_request', 'processing_activity', 'Betroffenenanfrage betrifft Verarbeitung'),
    ('privacy_request_control', 'privacy_request', 'control', 'Kontrolle unterstützt Bearbeitung der Betroffenenanfrage'),
    ('privacy_request_measure', 'privacy_request', 'measure', 'Maßnahme bearbeitet Betroffenenanfrage'),
    ('privacy_incident_processing', 'privacy_incident', 'processing_activity', 'Datenschutzvorfall betrifft Verarbeitung'),
    ('privacy_incident_control', 'privacy_incident', 'control', 'Kontrolle adressiert Datenschutzvorfall'),
    ('privacy_incident_measure', 'privacy_incident', 'measure', 'Maßnahme folgt aus Datenschutzvorfall'),
    ('privacy_incident_dpia', 'privacy_incident', 'dpia', 'Folgenabschätzung berücksichtigt Datenschutzvorfall'),
    ('privacy_processor_processing', 'privacy_processor', 'processing_activity', 'Auftragsverarbeitung betrifft Verarbeitung'),
    ('privacy_processor_supplier', 'privacy_processor', 'supplier', 'Dienstleister führt Auftragsverarbeitung durch'),
    ('privacy_processor_contract', 'privacy_processor', 'contract', 'Vertrag regelt Auftragsverarbeitung'),
    ('privacy_processor_control', 'privacy_processor', 'control', 'Kontrolle sichert Auftragsverarbeitung ab'),
    ('privacy_processor_measure', 'privacy_processor', 'measure', 'Maßnahme betrifft Auftragsverarbeitung'),
    ('privacy_transfer_processing', 'privacy_transfer', 'processing_activity', 'Drittlandübermittlung gehört zur Verarbeitung'),
    ('privacy_transfer_processor', 'privacy_transfer', 'privacy_processor', 'Auftragsverarbeitung umfasst Drittlandübermittlung'),
    ('privacy_transfer_supplier', 'privacy_transfer', 'supplier', 'Dienstleister ist an Drittlandübermittlung beteiligt'),
    ('privacy_transfer_control', 'privacy_transfer', 'control', 'Kontrolle sichert Drittlandübermittlung ab'),
    ('privacy_transfer_measure', 'privacy_transfer', 'measure', 'Maßnahme betrifft Drittlandübermittlung'),
    ('privacy_retention_processing', 'privacy_retention', 'processing_activity', 'Aufbewahrungs- und Löschregel gilt für Verarbeitung'),
    ('privacy_retention_control', 'privacy_retention', 'control', 'Kontrolle setzt Aufbewahrungs- und Löschregel um'),
    ('privacy_retention_measure', 'privacy_retention', 'measure', 'Maßnahme betrifft Aufbewahrung oder Löschung'),
    ('dpia_risk', 'dpia', 'risk', 'Risiko wird in der Datenschutz-Folgenabschätzung betrachtet'),
    ('dpia_measure', 'dpia', 'measure', 'Maßnahme folgt aus der Datenschutz-Folgenabschätzung');

ALTER TABLE evidence_links DROP CONSTRAINT evidence_links_target_kind;
ALTER TABLE evidence_links ADD CONSTRAINT evidence_links_target_kind CHECK (record_kind IN (
    'control', 'measure', 'audit_engagement', 'audit_test', 'audit_finding',
    'resilience_scenario', 'continuity_plan', 'continuity_exercise', 'ai_system', 'contract',
    'processing_activity', 'dpia', 'privacy_request', 'privacy_incident', 'privacy_processor',
    'privacy_transfer', 'privacy_retention'
));
