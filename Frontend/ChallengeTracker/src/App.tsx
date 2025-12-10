import './App.css'
import { AuthProvider } from './contexts/AuthContext'
import { Routes, Route } from 'react-router-dom'
import Dashboard from './pages/Dashboard'
import ChallengePage from './pages/ChallengePage'
import CreateChallenge from './pages/CreateChallenge'
import AuthGuard from './layouts/AuthGuard'
import Navbar from './components/Navbar'
import About from './pages/About'
import Login from './pages/Login'
import Register from './pages/Register'
import Footer from './components/Footer'



export default function App() {
  return (
    <AuthProvider>
      <div className="flex flex-col min-h-screen">
        <Navbar />
        <main className="flex-1 container py-6">
          <Routes>
            <Route path="/" element={<Dashboard />} />
            <Route path="/challenges/:id" element={<ChallengePage />} />
            <Route path="/create" element={<AuthGuard><CreateChallenge /></AuthGuard>} />
            <Route path="/about" element={<About />} />
            <Route path="/login" element={<Login />} />
            <Route path="/register" element={<Register />} />
          </Routes>
        </main>
        <Footer />
      </div>
    </AuthProvider>
  )
}
