import { render, screen } from '@testing-library/react'
import { describe, expect, it, vi } from 'vitest'
import { RecentReports } from './RecentReports'

// Fake the API answer for GET /api/incidents/mine.
function fakeMine(status: number, body: unknown) {
  vi.stubGlobal('fetch', vi.fn().mockResolvedValue(new Response(JSON.stringify(body), { status })))
}

describe('RecentReports', () => {
  it('shows a loading message first', () => {
    vi.stubGlobal('fetch', vi.fn(() => new Promise(() => {}))) // never answers
    render(<RecentReports />)
    expect(screen.getByRole('status')).toHaveTextContent('Loading your reports')
  })

  it('shows an empty message when the worker has no reports', async () => {
    fakeMine(200, [])
    render(<RecentReports />)
    expect(await screen.findByText(/No reports yet/)).toBeInTheDocument()
  })

  it('lists the reports from the API', async () => {
    fakeMine(200, [
      { id: 1, referenceNo: 'SS-2026-0001', type: 'Hazard', title: 'Slip near wash bay',
        severity: 'Medium', status: 'Submitted', reportedAt: '2026-11-21T15:22:24Z' },
    ])
    render(<RecentReports />)
    expect(await screen.findByText('Slip near wash bay')).toBeInTheDocument()
    expect(screen.getByText(/SS-2026-0001/)).toBeInTheDocument()
  })

  it('shows an error when the API fails', async () => {
    fakeMine(500, { message: 'Server error' })
    render(<RecentReports />)
    expect(await screen.findByRole('alert')).toHaveTextContent("Couldn't load your reports")
  })
})
