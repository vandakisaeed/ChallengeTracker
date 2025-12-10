import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { z } from 'zod'
import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { apiFetch } from '../utils/api'

const schema = z.object({
  title: z.string().min(3, 'Title too short'),
  description: z.string().optional(),
  visibility: z.enum(['Public', 'Private']).default('Public'),
  startDate: z.string().min(1, 'Start date is required'),
  endDate: z.string().min(1, 'End date is required'),
})

type FormData = z.infer<typeof schema>

function toUtcIso(dateStr: string) {
  // dateStr is expected as YYYY-MM-DD from <input type="date">
  const [y, m, d] = dateStr.split('-').map(Number)
  if (!y || !m || !d) return null
  const dt = new Date(Date.UTC(y, m - 1, d, 0, 0, 0))
  return dt.toISOString()
}

export default function CreateChallenge() {
  const navigate = useNavigate()
  const [error, setError] = useState<string | null>(null)
  const { register, handleSubmit, setError: setFieldError, formState: { errors, isSubmitting } } = useForm<FormData>({ resolver: zodResolver(schema) })

  async function onSubmit(data: FormData) {
    setError(null)
    // Convert date-only strings to ISO datetimes so server can parse
    const payload = {
      title: data.title,
      description: data.description || null,
      visibility: data.visibility,
      startDate: toUtcIso(data.startDate),
      endDate: toUtcIso(data.endDate),
    }

    try {
      const created = await apiFetch('/challenges', { method: 'POST', body: JSON.stringify(payload) })
      navigate(`/challenges/${created.id}`)
    } catch (err: any) {
      // Try to parse ProblemDetails JSON and map field errors
      try {
        const parsed = JSON.parse(err.message)
        if (parsed?.errors && typeof parsed.errors === 'object') {
          for (const [key, msgs] of Object.entries(parsed.errors)) {
            // server keys may be PascalCase; normalize to lower-first
            const field = key[0].toLowerCase() + key.slice(1)
            const message = Array.isArray(msgs) ? (msgs as string[]).join(', ') : String(msgs)
            setFieldError(field as any, { type: 'server', message })
          }
          return
        }

        if (parsed && parsed.title) setError(parsed.title + (parsed.detail ? ': ' + parsed.detail : ''))
        else setError(err.message)
      } catch {
        setError(err.message)
      }
    }
  }

  return (
    <div className="container py-8">
      <div className="card w-full max-w-3xl mx-auto bg-base-100 shadow">
        <div className="card-body">
          <h2 className="card-title">Create Challenge</h2>
          <p className="text-sm text-muted">Create a new challenge and invite others to join.</p>
          {error && <div className="alert alert-error mt-2"><div>{error}</div></div>}

          <form onSubmit={handleSubmit(onSubmit)} className="grid grid-cols-1 gap-4 mt-4">
            <div>
              <label className="label"><span className="label-text">Title</span></label>
              <input className={`input input-bordered w-full ${errors.title ? 'input-error' : ''}`} {...register('title')} />
              {errors.title && <div className="text-sm text-error mt-1">{errors.title.message}</div>}
            </div>

            <div>
              <label className="label"><span className="label-text">Description</span></label>
              <textarea className="textarea textarea-bordered w-full" {...register('description')} />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="label"><span className="label-text">Visibility</span></label>
                <select className="select select-bordered w-full" {...register('visibility')}>
                  <option>Public</option>
                  <option>Private</option>
                </select>
              </div>

              <div />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="label"><span className="label-text">Start Date</span></label>
                <input type="date" className={`input input-bordered w-full ${errors.startDate ? 'input-error' : ''}`} {...register('startDate')} />
                {errors.startDate && <div className="text-sm text-error mt-1">{errors.startDate.message}</div>}
              </div>

              <div>
                <label className="label"><span className="label-text">End Date</span></label>
                <input type="date" className={`input input-bordered w-full ${errors.endDate ? 'input-error' : ''}`} {...register('endDate')} />
                {errors.endDate && <div className="text-sm text-error mt-1">{errors.endDate.message}</div>}
              </div>
            </div>

            <div className="flex justify-end">
              <button className="btn btn-primary" type="submit" disabled={isSubmitting}>{isSubmitting ? 'Creating...' : 'Create Challenge'}</button>
            </div>
          </form>
        </div>
      </div>
    </div>
  )
}
