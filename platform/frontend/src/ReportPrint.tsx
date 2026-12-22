import type { DashboardData, Kind, Status } from './api';
import { kindInfo, statusLabels } from './Catalog';
import { Brand, dateLabel } from './ui';
import './report-print.css';

export interface PrivacyReportData {
  scope: string | null;
  as_of: string;
  activities: {
    id: string;
    code: string;
    title: string;
    scope: string;
    status: Status;
    owner: string;
    version: number;
    attributes: Record<string, string>;
    relations: { relation: string; id: string; kind: Kind; code: string; title: string; scope: string; status: Status }[];
  }[];
}

export type PrintableReport = { kind: 'privacy'; data: PrivacyReportData } | { kind: 'management'; data: DashboardData };

const privacySections = [
  { title: 'Rolle und Zuständigkeit', fields: [
    ['processing_role', 'Datenschutzrechtliche Rolle'],
    ['controller', 'Verantwortliche Stelle'],
    ['contacts', 'Kontakte, Vertretung und Datenschutzbeauftragte'],
    ['processing_categories', 'Kategorien der Verarbeitung im Auftrag'],
  ] },
  { title: 'Zweck und Gegenstand der Verarbeitung', fields: [
    ['purpose', 'Zweck der Verarbeitung'],
    ['legal_basis', 'Rechtsgrundlage'],
    ['data_subjects', 'Kategorien betroffener Personen'],
    ['personal_data_categories', 'Kategorien personenbezogener Daten'],
    ['recipients', 'Empfänger oder Empfängerkategorien'],
  ] },
  { title: 'Schutz und Datenlebenszyklus', fields: [
    ['transfers', 'Drittlandübermittlungen und Garantien'],
    ['retention', 'Aufbewahrungs- und Löschregeln'],
    ['technical_measures', 'Technische und organisatorische Maßnahmen'],
    ['review_due', 'Nächste Überprüfung'],
  ] },
];

type SummaryRow = readonly [label: string, value: number];

function PrintSummary({ title, rows }: { title: string; rows: SummaryRow[] }) {
  if (!rows.length) return null;
  return <section className="print-summary">
    <h2>{title}</h2>
    <table><thead><tr><th scope="col">Kennzahl</th><th scope="col">Anzahl</th></tr></thead>
      <tbody>{rows.map(([label, count]) => <tr key={label}><th scope="row">{label}</th><td>{count}</td></tr>)}</tbody>
    </table>
  </section>;
}

function ManagementPrint({ data }: { data: DashboardData }) {
  return <>
    <PrintSummary title="Registerbestand" rows={Object.entries(data.record_counts).map(([kind, count]) =>
      [kindInfo[kind as Kind]?.title ?? kind, count])} />
    {data.risk && <PrintSummary title="Risikobewertungen" rows={[
      ['Risiken insgesamt', data.risk.total], ['Mit Bewertung', data.risk.assessed],
      ['Ohne Bewertung', data.risk.unassessed], ['Mit älterem Risikostand', data.risk.stale],
    ]} />}
    {data.evidence && <PrintSummary title="Nachweislage" rows={[
      ['Erfasste Nachweise', data.evidence.total], ['Hinterlegte Dateien', data.evidence.files],
      ['Externe Referenzen', data.evidence.external], ['Abgelaufene Nachweise', data.evidence.expired],
      ['Controls ohne gültigen Nachweis', data.evidence.controls_without_current],
    ]} />}
  </>;
}

function PrivacyPrint({ data }: { data: PrivacyReportData }) {
  if (!data.activities.length) return <p>Für diesen Bericht sind keine Verarbeitungen erfasst.</p>;
  return <>
    <p className="print-register-count">{data.activities.length} {data.activities.length === 1 ? 'Verarbeitung' : 'Verarbeitungen'}</p>
    {data.activities.map(activity => <article className="print-activity" key={activity.id}>
      <header>
        <p>{[activity.code, `Version ${activity.version}`].filter(Boolean).join(' · ')}</p>
        <h2>{activity.title}</h2>
        <dl className="print-metadata">
          <div><dt>Geltungsbereich</dt><dd>{activity.scope || 'Ohne Bereich'}</dd></div>
          <div><dt>Status</dt><dd>{statusLabels[activity.status]}</dd></div>
          {activity.owner && <div><dt>Verantwortung</dt><dd>{activity.owner}</dd></div>}
        </dl>
      </header>
      {privacySections.map(({ title, fields }) => {
        const populated = fields.filter(([key]) => activity.attributes[key]?.trim());
        return populated.length > 0 && <section key={title}>
          <h3>{title}</h3>
          <dl className="print-fields">{populated.map(([key, label]) => {
            const value = activity.attributes[key];
            return <div key={key}><dt>{label}</dt>
              <dd>{key === 'review_due' && Number.isFinite(Date.parse(value)) ? dateLabel(value) : value}</dd></div>;
          })}</dl>
        </section>;
      })}
      {!!activity.relations.length && <section>
        <h3>Zugeordnete Registereinträge</h3>
        <table><thead><tr><th scope="col">Eintrag</th><th scope="col">Objektart</th>
          <th scope="col">Geltungsbereich</th><th scope="col">Status</th></tr></thead>
          <tbody>{activity.relations.map(relation => <tr key={`${relation.relation}:${relation.id}`}>
            <th scope="row">{[relation.code, relation.title].filter(Boolean).join(' · ')}</th>
            <td>{relation.relation === 'processing_control' ? 'TOM' : kindInfo[relation.kind].singular}</td>
            <td>{relation.scope || 'Ohne Bereich'}</td><td>{statusLabels[relation.status]}</td>
          </tr>)}</tbody>
        </table>
      </section>}
    </article>)}
  </>;
}

export function ReportPrint({ report, tenantName, contextLabel }: {
  report: PrintableReport; tenantName: string; contextLabel: string;
}) {
  const privacy = report.kind === 'privacy';
  return <section className="report-print-sheet" aria-label="Druckfassung des Berichts">
    <header className="print-cover">
      <Brand />
      <h1>{privacy ? 'Verzeichnis der Verarbeitungstätigkeiten' : 'Managementbericht'}</h1>
      <dl className="print-metadata">
        <div><dt>Mandant</dt><dd>{tenantName}</dd></div>
        <div><dt>Geltungsbereich</dt><dd>{report.data.scope ?? contextLabel}</dd></div>
        <div><dt>Berichtsstand</dt><dd><time dateTime={report.data.as_of}>{dateLabel(report.data.as_of)}</time></dd></div>
      </dl>
    </header>
    {report.kind === 'privacy' ? <PrivacyPrint data={report.data} /> : <ManagementPrint data={report.data} />}
  </section>;
}
