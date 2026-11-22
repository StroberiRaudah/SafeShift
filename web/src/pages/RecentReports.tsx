import { useEffect, useState } from 'react'
import { api } from '../api/client'
import type { IncidentSummary } from '../api/types'

// The "Recent reports" card on the worker's home screen.
// It shows one of 4 states: loading, error, empty, or the list.
export function RecentReports() {
  // 3 memory boxes: the list, "still loading?", and an error message
  const [reports, setReports] = useState<IncidentSummary[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')

  // When the screen opens: call GET /api/incidents/mine once
  useEffect(() => {
    api<IncidentSummary[]>('/api/incidents/mine')
      .then((data) => setReports(data))
      .catch(() => setError("Couldn't load your reports. Check your connection and try again."))
      .finally(() => setLoading(false))
  }, [])

  // STATE 1: loading
  if (loading) return <p className="muted small" role="status">Loading your reports…</p>

  // STATE 2: error
  if (error) return <p className="form-error" role="alert">{error}</p>

  // STATE 3: empty
  if (reports.length === 0)
    return <p className="muted small">No reports yet. Tap + to report a hazard.</p>

  // STATE 4: the list
  return (
    <ul className="report-list">
      {reports.map((r) => (
        <li key={r.id}>
          <p className="report-title">{r.title}</p>
          <span className="muted small report-meta">
            {r.referenceNo} · {r.status}
          </span>
        </li>
      ))}
    </ul>
  )
}
