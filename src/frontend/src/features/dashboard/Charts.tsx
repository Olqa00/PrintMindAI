import { Bar, BarChart, CartesianGrid, Pie, PieChart, ResponsiveContainer, Tooltip, XAxis, YAxis } from 'recharts'
import { Card } from '../../components/ui'
import type { Activity, Overview } from './dashboardApi'

const tooltip = { background: 'var(--card)', borderColor: 'var(--border)', borderRadius: 8, color: 'var(--foreground)' }

function Trend({ rows, title, field, color }: {
  rows: Activity[], title: string, field: 'runs' | 'grams' | 'cost', color: string
}) {
  const values = rows.map(r => ({ ...r, runs: r.completed + r.failed + r.cancelled }))
  return <Card>
    <h2>{title}</h2>
    {field === 'cost' && rows.every(r => r.cost == null) ? <p>No complete actual estimates in this currency.</p> :
      <ResponsiveContainer width="100%" height={210} minWidth={0}>
        <BarChart data={values} margin={{ top: 20, right: 12, bottom: 0, left: 0 }}>
          <CartesianGrid vertical={false} stroke="var(--border)" />
          <XAxis dataKey="date" tick={{ fill: 'var(--secondary)', fontSize: 11 }} minTickGap={12} />
          <YAxis allowDecimals={field !== 'runs'} tick={{ fill: 'var(--secondary)', fontSize: 11 }} width={52} />
          <Tooltip contentStyle={tooltip} itemStyle={{ color: 'var(--foreground)' }} cursor={{ fill: 'var(--muted)' }} />
          <Bar dataKey={field} name={title} fill={color} radius={[5, 5, 0, 0]} maxBarSize={38} isAnimationActive={false} />
        </BarChart>
      </ResponsiveContainer>}
  </Card>
}

export default function Charts({ data, currency }: { data: Overview, currency: string }) {
  const { activity, summary } = data
  const outcomes = [
    { name: 'Completed', value: summary.completed, fill: 'var(--primary)' },
    { name: 'Failed', value: summary.failed, fill: 'var(--error)' },
    { name: 'Cancelled', value: summary.cancelled, fill: 'var(--violet)' },
  ]
  return <section className="overview-grid" aria-label="Activity on days with finalized prints">
    <Trend rows={activity} field="runs" title="Finalized prints" color="var(--primary)" />
    <Trend rows={activity} field="grams" title="Material used (g)" color="var(--violet)" />
    <Trend rows={activity} field="cost" title={'Known costs · ' + currency} color="var(--warning)" />
    <Card>
      <h2>Outcomes</h2>
      <ResponsiveContainer width="100%" height={165} minWidth={0}>
        <PieChart>
          <Pie data={outcomes} dataKey="value" innerRadius={45} outerRadius={72} stroke="var(--card)" isAnimationActive={false} />
          <Tooltip contentStyle={tooltip} itemStyle={{ color: 'var(--foreground)' }} />
        </PieChart>
      </ResponsiveContainer>
      <div className="flex flex-wrap gap-3 justify-center text-sm">
        {outcomes.map(o => <span key={o.name} style={{ color: o.fill }}>{o.name} · {o.value}</span>)}
      </div>
    </Card>
    <details className="overview-table">
      <summary>Daily totals · days with finalized prints only</summary>
      <div className="overflow-auto">
        <table>
          <thead><tr>{['UTC date', 'Completed', 'Failed', 'Cancelled', 'Minutes', 'Grams', currency, 'Unpriced'].map(h => <th key={h}>{h}</th>)}</tr></thead>
          <tbody>{activity.map(r => <tr key={r.date}><th scope="row">{r.date}</th>
            <td>{r.completed}</td><td>{r.failed}</td><td>{r.cancelled}</td><td>{r.minutes}</td>
            <td>{r.grams}</td><td>{r.cost?.toFixed(2) ?? '—'}</td><td>{r.unpriced}</td></tr>)}</tbody>
        </table>
      </div>
    </details>
  </section>
}
