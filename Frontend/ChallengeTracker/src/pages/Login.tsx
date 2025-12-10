import { useState } from 'react'
import { useNavigate, useLocation } from 'react-router-dom'
import { useAuth } from '../contexts/AuthContext'

export default function Login() {
  const { login } = useAuth()
  const [email, setEmail] = useState('alice@example.com')
  const [password, setPassword] = useState('Password123!')
  const [error, setError] = useState<string | null>(null)
  const navigate = useNavigate()
  const loc = useLocation()

  async function handle(e: React.FormEvent) {
    e.preventDefault(); setError(null)
    try {
      await login(email, password)
      const from = (loc.state as any)?.from?.pathname || '/'
      navigate(from, { replace: true })
    } catch (err: any) {
      setError(err.message)
    }
  }

  return (
    <div className="container py-8">
      <div className="card w-full max-w-md mx-auto bg-base-100 shadow">
        <div className="card-body">
          <h2 className="card-title">Login</h2>
          {error && <div className="text-error">{error}</div>}
          <form onSubmit={handle} className="flex flex-col gap-3">
            <input className="input input-bordered" value={email} onChange={e => setEmail(e.target.value)} />
            <input className="input input-bordered" type="password" value={password} onChange={e => setPassword(e.target.value)} />
            <button className="btn btn-primary">Login</button>
          </form>
        </div>
      </div>
    </div>
  )
}
