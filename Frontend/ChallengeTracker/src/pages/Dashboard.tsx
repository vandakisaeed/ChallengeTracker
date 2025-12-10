import { useEffect, useState } from 'react'
import { apiFetch } from '../utils/api'
import type { Challenge } from '../types'
import { Link } from 'react-router-dom'

const visibilityOptions = ['All', 'Public', 'Private']
const statusOptions = ['All', 'Open', 'Running', 'Completed']

export default function Dashboard() {
  const [discover, setDiscover] = useState<Challenge[]>([])
  const [error, setError] = useState<string | null>(null)
  const [visibility, setVisibility] = useState('All')
  const [status, setStatus] = useState('Open')

  useEffect(() => {
    (async () => {
      try {
        const v = visibility === 'All' ? '' : visibility.toLowerCase()
        const s = status === 'All' ? '' : status.toLowerCase()
        const qs = `?${v ? 'visibility=' + v + '&' : ''}${s ? 'status=' + s : ''}`
        const data = await apiFetch('/challenges' + (qs === '?' ? '' : qs))
        setDiscover(data || [])
      } catch (e: any) {
        setError(e.message)
      }
    })()
  }, [visibility, status])

  return (
    <div>
      <h2>Discover</h2>
      <div className="flex gap-4 items-end mb-4">
        <div>
          <label className="label"><span className="label-text">Visibility</span></label>
          <select className="select select-bordered" value={visibility} onChange={e => setVisibility(e.target.value)}>
            {visibilityOptions.map(v => <option key={v}>{v}</option>)}
          </select>
        </div>

        <div>
          <label className="label"><span className="label-text">Status</span></label>
          <select className="select select-bordered" value={status} onChange={e => setStatus(e.target.value)}>
            {statusOptions.map(s => <option key={s}>{s}</option>)}
          </select>
        </div>
      </div>

      {error && <div className="text-error mb-2">{error}</div>}
      <ul className="divide-y">
        {discover.map((c) => (
          <li key={c.id} className="py-3">
            <Link to={`/challenges/${c.id}`} className="font-medium text-primary">{c.title}</Link>
            <div className="text-sm text-muted">{c.description}</div>
            <div className="text-xs text-muted">{c.visibility} — {c.status}</div>
          </li>
        ))}
      </ul>
    </div>
  )
}
