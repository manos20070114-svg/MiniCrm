import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { Chart as ChartJS, ArcElement, BarElement, CategoryScale, LinearScale, Tooltip, Legend } from 'chart.js'
import { Bar, Doughnut } from 'react-chartjs-2'
import { getContacts } from '../api/contacts.js'
import { getMetrics, channelLabel } from '../api/notifications.js'
import Icon from '../components/Icon.jsx'
import { PageHeader, Alert, Loading } from '../components/ui.jsx'

ChartJS.register(ArcElement, BarElement, CategoryScale, LinearScale, Tooltip, Legend)

// Colours from styles.css (dark theme)
const OK = '#3FB950'
const BAD = '#F85149'
const GRID = '#2A313C'
const TEXT = '#9DA7B3'
ChartJS.defaults.color = TEXT
ChartJS.defaults.font.family = 'Inter, system-ui, sans-serif'

// Expected shape of GET /api/metrics (Lesson 14):
// { totalContacts, totalSent, succeeded, failed,
//   byChannel: [ { channel: "Email", succeeded: 10, failed: 2 }, ... ] }
export default function DashboardPage() {
  const [metrics, setMetrics] = useState(null)
  const [missing, setMissing] = useState(false)
  const [contactCount, setContactCount] = useState(null)
  const [error, setError] = useState('')

  useEffect(() => {
    getMetrics()
      .then(setMetrics)
      .catch((err) => {
        if (err.status === 404) setMissing(true)
        else setError(err.message)
      })
    getContacts(1, 1).then((r) => setContactCount(r.totalCount)).catch(() => {})
  }, [])

  const kpis = [
    { label: 'Contacts', value: metrics?.totalContacts ?? contactCount },
    { label: 'Notifications sent', value: metrics?.totalSent },
    { label: 'Succeeded', value: metrics?.succeeded, tone: 'ok' },
    { label: 'Failed', value: metrics?.failed, tone: 'bad' },
  ]

  const rate = metrics && metrics.totalSent > 0 ? Math.round((metrics.succeeded / metrics.totalSent) * 100) : null

  return (
    <>
      <PageHeader title="Dashboard">
        <Link className="btn btn-primary" to="/send"><Icon name="send" size={16} /> Send notification</Link>
      </PageHeader>

      <Alert>{error}</Alert>
      {missing && (
        <Alert kind="info">
          Charts appear once the API has <code>GET /api/metrics</code> (Lesson 14). Contacts already work.
        </Alert>
      )}

      <div className="kpis">
        {kpis.map((k) => (
          <div key={k.label} className="card kpi">
            <span className={`kpi-label ${k.tone ?? ''}`}>{k.label}</span>
            <span className="kpi-value mono">{k.value ?? '–'}</span>
          </div>
        ))}
      </div>

      {!metrics && !missing && !error && <Loading />}

      {metrics && (
        <div className="charts">
          <section className="card card-pad chart-wide">
            <h2>Sends per channel</h2>
            <div className="chart-box">
              <Bar
                data={{
                  labels: metrics.byChannel.map((c) => channelLabel(c.channel)),
                  datasets: [
                    { label: 'Succeeded', data: metrics.byChannel.map((c) => c.succeeded), backgroundColor: OK, borderRadius: 4 },
                    { label: 'Failed', data: metrics.byChannel.map((c) => c.failed), backgroundColor: BAD, borderRadius: 4 },
                  ],
                }}
                options={{
                  maintainAspectRatio: false,
                  scales: {
                    x: { stacked: true, grid: { color: GRID } },
                    y: { stacked: true, beginAtZero: true, grid: { color: GRID }, ticks: { precision: 0 } },
                  },
                  plugins: { legend: { position: 'bottom' } },
                }}
              />
            </div>
          </section>
          <section className="card card-pad">
            <h2>Success rate</h2>
            <div className="chart-box donut">
              <Doughnut
                data={{
                  labels: ['Succeeded', 'Failed'],
                  datasets: [{ data: [metrics.succeeded, metrics.failed], backgroundColor: [OK, BAD], borderColor: '#161B22', borderWidth: 3 }],
                }}
                options={{ maintainAspectRatio: false, cutout: '70%', plugins: { legend: { position: 'bottom' } } }}
              />
              <span className="donut-center mono">{rate === null ? '–' : `${rate}%`}</span>
            </div>
          </section>
        </div>
      )}
    </>
  )
}
