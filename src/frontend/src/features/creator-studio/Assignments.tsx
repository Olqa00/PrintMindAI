import type { Library, Links } from './mediaApi'

export function Assignments({ data, links, update }: { data: Library, links: Links, update: (value: Links) => void }) {
  return <div className="job-grid">
    <label>Project<select value={links.projectId ?? ''} onChange={e => update({ projectId: e.target.value || null, jobId: null })}>
      <option value="">Unassigned</option>
      {data.projects.map(p => <option key={p.id} value={p.id}>{p.details.title}</option>)}
      {data.archived.filter(p => p.id === links.projectId).map(p =>
        <option key={p.id} value={p.id} disabled>{p.details.title} (archived)</option>)}
    </select></label>
    <label>Print job<select disabled={!links.projectId} value={links.jobId ?? ''}
      onChange={e => update({ ...links, jobId: e.target.value || null })}>
      <option value="">No job</option>
      {data.jobs.filter(job => job.plan.projectId === links.projectId).map(job =>
        <option key={job.id} value={job.id}>{job.status} · #{job.id.slice(0, 8)}</option>)}
    </select></label>
  </div>
}
