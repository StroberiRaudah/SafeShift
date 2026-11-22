// The shapes of the JSON the API sends back. They match the C# records in AuthController.cs.

export type Role = 'Worker' | 'Supervisor' | 'HseAdmin'

export interface User {
  id: string
  fullName: string
  email: string
  role: Role
  siteId: number | null
  siteName: string | null
}

// One row in "My Reports". Matches the C# record IncidentSummary.cs.
export interface IncidentSummary {
  id: number
  referenceNo: string // SS-2026-0001
  type: 'Hazard' | 'NearMiss' | 'Incident'
  title: string
  severity: 'Low' | 'Medium' | 'High'
  status: 'Submitted' | 'InReview' | 'InfoRequested' | 'ActionOpen' | 'Closed'
  reportedAt: string // ISO date
}

export interface LoginResponse {
  token: string
  expiresAt: string // ISO date, e.g. "2026-11-02T14:00:00Z"
  user: User
}
