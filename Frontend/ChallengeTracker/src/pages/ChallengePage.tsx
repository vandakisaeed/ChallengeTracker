import { useEffect, useState } from 'react'
import { useParams, useNavigate } from 'react-router-dom'
import { apiFetch } from '../utils/api'
import type { Challenge } from '../types'
import { useAuth } from '../contexts/AuthContext'

export default function ChallengePage() {
  const { id } = useParams()
  const [challenge, setChallenge] = useState<Challenge | null>(null)
  const [error, setError] = useState<string | null>(null)
  const [joined, setJoined] = useState(false)
  const { user } = useAuth()
  const navigate = useNavigate()

  useEffect(() => {
    if (!id) return
    ;(async () => {
      try {
        const data = await apiFetch(`/challenges/${id}`)
        setChallenge(data)
      } catch (e: any) {
        setError(e.message)
      }
    })()
  }, [id])

  if (error) return <div style={{ color: 'red' }}>{error}</div>
  if (!challenge) return <div>Loading...</div>
  async function handleDelete() {
    if (!challenge) return
    if (!confirm('Delete this challenge?')) return
    try {
      await apiFetch(`/challenges/${challenge.id}`, { method: 'DELETE' })
      navigate('/')
    } catch (e: any) {
      setError(e.message)
    }
  }

  async function handleJoin() {
    if (!challenge) return
    try {
      await apiFetch(`/challenges/${challenge.id}/join`, { method: 'POST' })
      setJoined(true)
    } catch (e: any) {
      setError(e.message)
    }
  }

  async function changeStatus(s: string) {
    if (!challenge) return
    try {
      await apiFetch(`/challenges/${challenge.id}/status`, { method: 'PATCH', body: JSON.stringify({ status: s }) })
      const refreshed = await apiFetch(`/challenges/${challenge.id}`)
      setChallenge(refreshed)
    } catch (e: any) {
      setError(e.message)
    }
  }

  return (
    <div>
      <h2 className="text-2xl font-bold">{challenge.title}</h2>
      <p className="mt-2">{challenge.description}</p>
      <div className="mt-3">Status: <strong>{challenge.status}</strong></div>
      <div className="text-sm text-muted">Window: {challenge.startDate} → {challenge.endDate}</div>

      {user && user.id === challenge.ownerId && (
        <div className="mt-4 flex gap-2">
          <button className="btn btn-sm" onClick={() => navigate(`/create?edit=${challenge.id}`)}>Edit</button>
          <button className="btn btn-sm btn-error" onClick={handleDelete}>Delete</button>
          <div className="dropdown dropdown-end">
            <button tabIndex={0} className="btn btn-sm">Change Status</button>
            <ul tabIndex={0} className="dropdown-content menu p-2 shadow bg-base-100 rounded-box w-52">
              <li><a onClick={() => changeStatus('Open')}>Open</a></li>
              <li><a onClick={() => changeStatus('Running')}>Running</a></li>
              <li><a onClick={() => changeStatus('Completed')}>Completed</a></li>
            </ul>
          </div>
        </div>
      )}
      {user && user.id !== challenge.ownerId && challenge.visibility === 'Public' && (
        <div className="mt-4">
          <button className="btn btn-primary" onClick={handleJoin} disabled={joined}>{joined ? 'Added' : 'Add to my challenges'}</button>
        </div>
      )}
    </div>
  )
}
