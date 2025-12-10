import { Link, useNavigate } from 'react-router-dom'
import { useAuth } from '../contexts/AuthContext'
import { useForm } from 'react-hook-form'
import { z } from 'zod'
import { zodResolver } from '@hookform/resolvers/zod'
import { ApiError } from '../utils/api'

const schema = z.object({
  displayName: z.string().min(2, 'Display name should be at least 2 characters'),
  email: z.string().email('Invalid email'),
  password: z.string().min(8, 'Password must be at least 8 characters'),
  confirm: z.string().min(1, 'Please confirm password'),
}).refine(data => data.password === data.confirm, {
  message: "Passwords don't match",
  path: ['confirm'],
})

type FormValues = z.infer<typeof schema>

export default function Register() {
  const { register: authRegister } = useAuth()
  const navigate = useNavigate()

  const { register, handleSubmit, setError, formState: { errors, isSubmitting } } = useForm<FormValues>({
    resolver: zodResolver(schema),
  })

  async function onSubmit(values: FormValues) {
    try {
      // call register on context which will call the API and then auto-login
      await authRegister(values.displayName, values.email, values.password)
      navigate('/')
    } catch (err: any) {
      if (err instanceof ApiError && err.problem?.errors) {
        // server-side validation errors come in shape { errors: { field: [messages] } }
        const errs = err.problem.errors as Record<string, string[]>
        for (const key of Object.keys(errs)) {
          // map server field names to our form field names when necessary
          const field = key === 'DisplayName' ? 'displayName' : key === 'Email' ? 'email' : key === 'Password' ? 'password' : key.toLowerCase()
          setError(field as any, { message: errs[key].join(' ') })
        }
        return
      }
      // fallback: set a form-level error
      setError('displayName' as any, { message: err?.message || 'Registration failed' })
    }
  }

  return (
    <div className="container py-8">
      <div className="card w-full max-w-md mx-auto bg-base-100 shadow">
        <div className="card-body">
          <h2 className="card-title">Create account</h2>
          <form onSubmit={handleSubmit(onSubmit)} className="flex flex-col gap-3">
            <input className="input input-bordered" placeholder="Display name" {...register('displayName')} />
            {errors.displayName && <div className="text-error">{errors.displayName.message}</div>}

            <input className="input input-bordered" placeholder="Email" {...register('email')} />
            {errors.email && <div className="text-error">{errors.email.message}</div>}

            <input className="input input-bordered" type="password" placeholder="Password" {...register('password')} />
            {errors.password && <div className="text-error">{errors.password.message}</div>}

            <input className="input input-bordered" type="password" placeholder="Confirm password" {...register('confirm')} />
            {errors.confirm && <div className="text-error">{errors.confirm.message}</div>}

            <button className="btn btn-primary" disabled={isSubmitting}>{isSubmitting ? 'Creating...' : 'Create account'}</button>
          </form>

          <div className="mt-4 text-sm">
            Already have an account? <Link to="/login" className="link">Login</Link>
          </div>
        </div>
      </div>
    </div>
  )
}
