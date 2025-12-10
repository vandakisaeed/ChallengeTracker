import { Link } from 'react-router-dom'
import { useAuth } from '../contexts/AuthContext'

export default function Navbar() {
  const { user, logout } = useAuth()
  return (
    <div className="navbar bg-base-100 shadow-sm">
      <div className="container">
        <div className="flex-1">
          <Link to="/" className="btn btn-ghost normal-case text-xl">ChallengeTracker</Link>
        </div>
        <div className="flex-none">
          <Link to="/" className="btn btn-ghost">Discover</Link>
          <Link to="/create" className="btn btn-ghost">Create</Link>
          <Link to="/about" className="btn btn-ghost">About</Link>
          {user ? (
            <div className="ml-2">
              <span className="mr-2">{user.displayName}</span>
              <button className="btn btn-sm" onClick={() => logout()}>Logout</button>
            </div>
          ) : (
            <div className="flex items-center gap-2">
              <Link to="/register" className="btn btn-ghost">Sign Up</Link>
              <Link to="/login" className="btn btn-primary">Login</Link>
            </div>
          )}
        </div>
      </div>
    </div>
  )
}
