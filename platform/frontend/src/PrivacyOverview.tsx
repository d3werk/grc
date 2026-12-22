import { useEffect, useState } from 'react';
import { ArrowRight, BellRing, CalendarClock, ChartNoAxesCombined, Fingerprint, LayoutDashboard, Plus, ShieldCheck, UserRound } from 'lucide-react';
import type { CatalogRecord, RecordLink, Status } from './api';
import { kindInfo, recordTitle, statusLabels } from './Catalog';
import type { CatalogColumn } from './ModuleWorkspace';
import { dateLabel, Empty } from './ui';
import './privacy.css';

const registerGroups = [
  { title: 'Verarbeitungen und Schutzmaßnahmen', pages: ['processing_activity', 'tom', 'dpia'] },
  { title: 'Datenschutzvorgänge', pages: ['privacy_request', 'privacy_incident'] },
  { title: 'Verträge und Datenlebenszyklus', pages: ['privacy_processor', 'privacy_transfer', 'privacy_retention'] },
] as const;
type Register = (typeof registerGroups)[number]['pages'][number];
type Destination = Register | 'privacy_management';
type Navigate = (page: Destination, id?: string, create?: boolean) => void;

const registers: readonly Register[] = registerGroups.flatMap(group => [...group.pages]);
const shortLabels: Partial<Record<Register, string>> = {
  processing_activity: 'Verarbeitungsverzeichnis',
  dpia: 'Folgenabschätzungen',
};
const tomInfo = {
  title: 'Technische und organisatorische Maßnahmen', icon: ShieldCheck,
  description: 'Mit Verarbeitungen verknüpfte Controls und ihre nächsten Wirksamkeitsprüfungen einsehen.',
};
const registerInfo = (page: Register) => page === 'tom' ? tomInfo : kindInfo[page];
const registerLabel = (page: Register) => page === 'tom' ? 'TOM' : shortLabels[page] ?? kindInfo[page].title;

export function isPrivacyRegister(page: string): page is Register {
  return registers.some(kind => kind === page);
}

export const privacyColumns: Partial<Record<Register, CatalogColumn[]>> = {
  processing_activity: [{ key: 'review_due', label: 'Nächste Prüfung' }],
  tom: [{ key: 'next_test_due', label: 'Nächste Wirksamkeitsprüfung' }],
  dpia: [{ key: 'review_due', label: 'Nächste Prüfung' }],
  privacy_request: [{ key: 'due_on', label: 'Antwortfrist' }],
  privacy_incident: [{ key: 'risk_level', label: 'Risiko' }],
  privacy_processor: [{ key: 'review_due', label: 'Nächste Prüfung' }],
  privacy_transfer: [{ key: 'destination_country', label: 'Drittland' }, { key: 'review_due', label: 'Nächste Prüfung' }],
  privacy_retention: [{ key: 'review_due', label: 'Nächste Prüfung' }],
};

export function privacyControlLinks(rows: CatalogRecord[], links: RecordLink[]) {
  const processingIds = new Set(rows.filter(record => record.kind === 'processing_activity' && record.status !== 'archived')
    .map(record => record.id));
  const controlIds = new Set(rows.filter(record => record.kind === 'control' && record.status !== 'archived')
    .map(record => record.id));
  const processingWithControls = new Set<string>();
  const linkedControlIds = new Set<string>();
  for (const link of links) {
    if (link.kind !== 'processing_control' || !processingIds.has(link.from_id) || !controlIds.has(link.to_id)) continue;
    processingWithControls.add(link.from_id);
    linkedControlIds.add(link.to_id);
  }
  return { processingWithControls, linkedControlIds };
}

export function PrivacyNavigation({ active, navigate }: { active: Destination; navigate: Navigate }) {
  return <nav className="privacy-navigation" aria-label="Ansichten für Datenschutzmanagement">
    <button className="privacy-nav-overview" type="button" aria-current={active === 'privacy_management' ? 'page' : undefined}
      onClick={() => navigate('privacy_management')}><LayoutDashboard size={16} aria-hidden="true" /> Datenschutzübersicht</button>
    <div className="privacy-nav-groups">
      {registerGroups.map((group, index) => <section key={group.title} className="privacy-nav-group"
        aria-labelledby={`privacy-nav-group-${index}`}>
        <h2 id={`privacy-nav-group-${index}`}>{group.title}</h2>
        <div className="privacy-nav-links">
          {group.pages.map(page => <button key={page} type="button" aria-current={active === page ? 'page' : undefined}
            aria-label={`${registerLabel(page)} im Datenschutzmanagement`}
            onClick={() => navigate(page)}>{registerLabel(page)}</button>)}
        </div>
      </section>)}
    </div>
  </nav>;
}

type Deadline = { record: CatalogRecord; page: Register; due: Date; label: string; dateOnly?: string };
const timestamp = new Intl.DateTimeFormat('de-DE', { dateStyle: 'medium', timeStyle: 'short' });

function deadline(record: CatalogRecord): Deadline | undefined {
  if (record.status === 'archived' || record.status === 'completed') return undefined;
  const attrs = record.attributes;
  if (record.kind === 'privacy_incident') {
    const documentedNoBreach = attrs.breach_assessment === 'Keine Datenschutzverletzung' && Boolean(attrs.notification_rationale?.trim());
    const documentedException = attrs.authority_decision === 'Nicht erforderlich' &&
      attrs.risk_level === 'Voraussichtlich kein Risiko' && Boolean(attrs.notification_rationale?.trim());
    if (attrs.responsibility_role !== 'Verantwortlicher' || attrs.authority_notified_at || documentedNoBreach || documentedException) return undefined;
    const time = attrs.authority_due_at
      ? Date.parse(attrs.authority_due_at) : Date.parse(attrs.aware_at) + 72 * 60 * 60 * 1000;
    return Number.isFinite(time) ? { record, page: record.kind, due: new Date(time),
      label: attrs.authority_due_at ? 'Gespeicherte Meldefrist' : '72-Stunden-Richtwert' } : undefined;
  }
  if (record.kind !== 'control' && !isPrivacyRegister(record.kind)) return undefined;
  const page = record.kind === 'control' ? 'tom' : record.kind;
  const request = record.kind === 'privacy_request';
  if (request && (attrs.responded_on || attrs.decision === 'Zurückgezogen')) return undefined;
  const dateOnly = request ? attrs.due_on : page === 'tom' ? attrs.next_test_due : attrs.review_due;
  if (!dateOnly) return undefined;
  const due = new Date(`${dateOnly}T23:59:59.999`);
  if (!Number.isFinite(due.valueOf())) return undefined;
  const label = request ? 'Geprüfte Antwortfrist' : page === 'tom' ? 'Wirksamkeitsprüfung' : 'Geplante Überprüfung';
  return { record, page, due, label, dateOnly };
}

const statuses = ['draft', 'in_review', 'active', 'completed'] as const satisfies readonly Status[];

export function PrivacyOverview({ rows, coverage, contextLabel, write, navigate }: {
  rows: CatalogRecord[];
  coverage: ReturnType<typeof privacyControlLinks>;
  contextLabel: string;
  write: boolean;
  navigate: Navigate;
}) {
  const [allDeadlines, setAllDeadlines] = useState(false);
  const [now, setNow] = useState(() => new Date());
  useEffect(() => {
    const timer = window.setInterval(() => setNow(new Date()), 60_000);
    return () => window.clearInterval(timer);
  }, []);
  const records = rows.filter(row => row.status !== 'archived' && (
    row.kind === 'control' ? coverage.linkedControlIds.has(row.id) : isPrivacyRegister(row.kind)
  ));
  const inRegister = (page: Register) => records.filter(row => row.kind === (page === 'tom' ? 'control' : page));
  const processing = inRegister('processing_activity').length;
  const openRequests = inRegister('privacy_request').filter(row =>
    row.status !== 'completed' && !row.attributes.responded_on && row.attributes.decision !== 'Zurückgezogen').length;
  const openIncidents = inRegister('privacy_incident').filter(row => row.status !== 'completed').length;
  const throughNextWeek = new Date(now.getFullYear(), now.getMonth(), now.getDate() + 8);
  const allDates = records.map(deadline).filter((value): value is Deadline => value !== undefined)
    .sort((left, right) => left.due.valueOf() - right.due.valueOf() || left.record.title.localeCompare(right.record.title, 'de'));
  const overdue = allDates.filter(item => item.due < now).length;
  const upcoming = allDates.filter(item => item.due >= now && item.due < throughNextWeek).length;
  const scheduled = allDeadlines ? allDates : allDates.slice(0, 6);
  const metrics = [
    { page: 'processing_activity', label: 'Verarbeitungen', count: processing, icon: Fingerprint },
    { page: 'tom', label: 'Zugeordnete TOM', count: coverage.linkedControlIds.size, icon: ShieldCheck },
    { page: 'privacy_request', label: 'Offene Anfragen', count: openRequests, icon: UserRound },
    { page: 'privacy_incident', label: 'Offene Vorfälle', count: openIncidents, icon: BellRing },
  ] as const;

  return <section className="page privacy-overview">
    <header className="hero privacy-hero">
      <div className="hero-copy">
        <div className="hero-context"><Fingerprint size={17} aria-hidden="true" /> {contextLabel}</div>
        <h1>Datenschutzmanagement</h1>
        <p>Verarbeitungen, Schutzmaßnahmen, Vorgänge und Prüffristen im Überblick.</p>
      </div>
      {write && <div className="hero-actions">
        <button type="button" className="light-button" onClick={() => navigate('privacy_request', undefined, true)}>
          <Plus size={17} aria-hidden="true" /> Anfrage erfassen</button>
        <button type="button" className="hero-outline" onClick={() => navigate('privacy_incident', undefined, true)}>
          <BellRing size={17} aria-hidden="true" /> Vorfall erfassen</button>
      </div>}
    </header>
    <section className="metric-grid" aria-label="Datenschutzkennzahlen">
      {metrics.map(({ page, icon: Icon, label, count }) => <button className="metric" type="button" key={page}
        onClick={() => navigate(page)}>
        <span className="metric-top"><span className="glyph"><Icon size={20} aria-hidden="true" /></span>
          <ArrowRight size={16} aria-hidden="true" /></span>
        <strong>{count}</strong><span>{label}</span>
      </button>)}
    </section>
    <div className="privacy-workbench">
      <section className="panel" aria-labelledby="privacy-deadlines">
        <div className="panel-title"><h2 id="privacy-deadlines"><CalendarClock size={20} aria-hidden="true" /> Fristen und Prüfungen</h2></div>
        <dl className="privacy-deadline-summary">
          <div className={overdue ? 'privacy-is-overdue' : undefined}><dt>Überfällig</dt><dd>{overdue}</dd></div>
          <div><dt>Bis in sieben Tagen</dt><dd>{upcoming}</dd></div>
        </dl>
        {scheduled.length ? <ul className="privacy-deadlines">
          {scheduled.map(({ record, page, dateOnly, due, label }) => <li key={record.id}>
            <div>
              <button type="button" className="link-button" onClick={() => navigate(page, record.id)}>{recordTitle(record)}</button>
              <small>{label} · {record.owner || 'Ohne Verantwortung'}</small>
            </div>
            <div className="privacy-deadline-time">
              <time dateTime={dateOnly ?? due.toISOString()}>{dateOnly ? dateLabel(dateOnly) : timestamp.format(due)}</time>
              {due < now && <small className="privacy-is-overdue">Überfällig</small>}
            </div>
          </li>)}
        </ul> : <Empty title="Keine offenen Termine">
          Bestätigte Antwortfristen, Meldefristen und geplante Überprüfungen erscheinen hier.</Empty>}
        {allDates.length > 6 && <button className="link-button" type="button" onClick={() => setAllDeadlines(!allDeadlines)}>
          {allDeadlines ? 'Nur die nächsten sechs anzeigen' : `Alle ${allDates.length} offenen Termine anzeigen`}</button>}
      </section>
      <section className="panel" aria-labelledby="privacy-progress">
        <div className="panel-title"><h2 id="privacy-progress"><ChartNoAxesCombined size={20} aria-hidden="true" /> Bearbeitungsstand</h2></div>
        <div className="privacy-progress-summary">
          <strong>{coverage.processingWithControls.size} von {processing}</strong>
          <span>Verarbeitungen mit zugeordneten TOM</span>
          {processing > 0 && <progress max={processing} value={coverage.processingWithControls.size}
            aria-label="Verarbeitungen mit zugeordneten TOM" />}
        </div>
        <ul className="privacy-status-list">
          {(['dpia', 'privacy_request', 'privacy_incident'] as const).map(page => {
            const items = inRegister(page);
            const counts = statuses.map(status => ({ status, count: items.filter(record => record.status === status).length }));
            return <li key={page}>
              <button className="link-button" type="button" onClick={() => navigate(page)}>{registerLabel(page)}</button>
              {!!items.length && <div className="privacy-status-bar" aria-hidden="true">{counts.map(({ status, count }) => count > 0
                && <span key={status} className={`privacy-status-${status}`} style={{ flexGrow: count }} />)}</div>}
              <small>{items.length
                ? counts.filter(({ count }) => count > 0).map(({ status, count }) => `${count} ${statusLabels[status]}`).join(' · ')
                : 'Keine Einträge'}</small>
            </li>;
          })}
        </ul>
      </section>
    </div>
    {registerGroups.map(group => <section key={group.title} className="privacy-register-group">
      <h2>{group.title}</h2>
      <div className="privacy-register-grid">
        {group.pages.map(page => {
          const meta = registerInfo(page);
          const Icon = meta.icon;
          const count = inRegister(page).length;
          return <section className="panel privacy-register" key={page}>
            <div className="privacy-register-heading">
              <span className="glyph"><Icon size={19} aria-hidden="true" /></span>
              <h3>{registerLabel(page)}</h3>
              <span className="privacy-register-count" aria-label={`${count} Einträge`}>{count}</span>
            </div>
            <p>{meta.description}</p>
            <button type="button" className="link-button" aria-label={`${registerLabel(page)} öffnen`} onClick={() => navigate(page)}>
              Register öffnen <ArrowRight size={16} aria-hidden="true" /></button>
          </section>;
        })}
      </div>
    </section>)}
  </section>;
}
