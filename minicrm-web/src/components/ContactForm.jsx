import { useState } from 'react'
import { Alert } from './ui.jsx'

// Used for BOTH "New contact" and "Edit contact".
// The same rules as the API: first name, last name and email are required.
export default function ContactForm({ initial, submitLabel, onSubmit, onCancel }) {
  const [form, setForm] = useState({
    firstName: initial?.firstName ?? '',
    lastName: initial?.lastName ?? '',
    email: initial?.email ?? '',
    phoneNumber: initial?.phoneNumber ?? '',
  })
  const [error, setError] = useState('')
  const [saving, setSaving] = useState(false)

  const change = (field) => (e) => setForm({ ...form, [field]: e.target.value })

  async function submit(e) {
    e.preventDefault()
    setError('')
    setSaving(true)
    try {
      await onSubmit({ ...form, phoneNumber: form.phoneNumber.trim() || null })
    } catch (err) {
      // 409 from the API = the email belongs to another contact
      setError(err.status === 409 ? 'This email already belongs to another contact. Please use a different one.' : err.message)
      setSaving(false)
    }
  }

  return (
    <form onSubmit={submit} className="form">
      <div className="form-row">
        <label className="field">
          <span>First name</span>
          <input required value={form.firstName} onChange={change('firstName')} autoComplete="given-name" />
        </label>
        <label className="field">
          <span>Last name</span>
          <input required value={form.lastName} onChange={change('lastName')} autoComplete="family-name" />
        </label>
      </div>
      <label className="field">
        <span>Email</span>
        <input required type="email" value={form.email} onChange={change('email')} autoComplete="email" />
      </label>
      <label className="field">
        <span>Phone number <em className="muted">(optional)</em></span>
        <input type="tel" value={form.phoneNumber} onChange={change('phoneNumber')} autoComplete="tel" />
      </label>
      <Alert>{error}</Alert>
      <div className="form-actions">
        <button type="button" className="btn btn-ghost" onClick={onCancel}>Cancel</button>
        <button type="submit" className="btn btn-primary" disabled={saving}>{saving ? 'Saving…' : submitLabel}</button>
      </div>
    </form>
  )
}
