import { useEffect, useState } from 'react'
import { Link, useSearchParams } from 'react-router-dom'
import { getContacts } from '../api/contacts.js'
import { CHANNELS, channelLabel, sendNotification } from '../api/notifications.js'
import Icon from '../components/Icon.jsx'
import { PageHeader, Alert, StatusChip } from '../components/ui.jsx'

export default function SendNotificationPage() {
  const [params] = useSearchParams()
  const [contacts, setContacts] = useState([])
  const [contactId, setContactId] = useState(params.get('contact') ?? '')
  const [channels, setChannels] = useState(['Email'])
  const [subject, setSubject] = useState('')
  const [body, setBody] = useState('')
  const [sending, setSending] = useState(false)
  const [error, setError] = useState('')
  const [results, setResults] = useState(null)

  // The API returns at most 100 per page: enough for a picker in a small CRM.
  useEffect(() => {
    getContacts(1, 100).then((r) => setContacts(r.items)).catch((err) => setError(err.message))
  }, [])

  const selected = contacts.find((c) => c.id === contactId)

  const toggle = (channel) =>
    setChannels(channels.includes(channel) ? channels.filter((c) => c !== channel) : [...channels, channel])

  async function submit(e) {
    e.preventDefault()
    setError('')
    setResults(null)
    if (channels.length === 0) {
      setError('Pick at least one channel.')
      return
    }
    setSending(true)
    try {
      const r = await sendNotification({ contactId, channels, subject: subject || null, body })
      setResults(r)
    } catch (err) {
      setError(err.message)
    } finally {
      setSending(false)
    }
  }

  return (
    <>
      <PageHeader title="Send notification" />
      <div className="split">
        <form className="card card-pad form" onSubmit={submit}>
          <label className="field">
            <span>Contact</span>
            <select required value={contactId} onChange={(e) => setContactId(e.target.value)}>
              <option value="" disabled>Choose a contact…</option>
              {contacts.map((c) => (
                <option key={c.id} value={c.id}>{c.firstName} {c.lastName} ({c.email})</option>
              ))}
            </select>
          </label>
          {selected && (
            <p className="muted small">
              Email: {selected.email} · Phone: {selected.phoneNumber ?? 'none (SMS and Viber will fail)'}
            </p>
          )}

          <fieldset className="field">
            <legend>Channels</legend>
            <div className="channel-grid">
              {CHANNELS.map((ch) => (
                <label key={ch} className={`channel ${channels.includes(ch) ? 'on' : ''}`}>
                  <input type="checkbox" checked={channels.includes(ch)} onChange={() => toggle(ch)} />
                  <span>{channelLabel(ch)}</span>
                </label>
              ))}
            </div>
          </fieldset>

          <label className="field">
            <span>Subject <em className="muted">(optional, used by email)</em></span>
            <input value={subject} onChange={(e) => setSubject(e.target.value)} placeholder="Message from MiniCRM" />
          </label>
          <label className="field">
            <span>Message</span>
            <textarea required rows={6} value={body} onChange={(e) => setBody(e.target.value)} />
          </label>

          <Alert>{error}</Alert>
          <div className="form-actions">
            <button type="submit" className="btn btn-primary" disabled={sending}>
              <Icon name="send" size={16} /> {sending ? 'Sending…' : 'Send'}
            </button>
          </div>
        </form>

        <section className="card card-pad results" aria-live="polite">
          <h2>Results</h2>
          {!results && <p className="muted">Each channel reports back here: what worked, and why something didn't.</p>}
          {results?.map((r) => (
            <div key={r.channel} className={`result ${r.status === 'Succeeded' ? 'result-ok' : 'result-bad'}`}>
              <div className="result-head">
                <strong>{channelLabel(r.channel)}</strong>
                <StatusChip status={r.status} />
              </div>
              <p className="muted small">Provider: <span className="mono">{r.provider}</span></p>
              {r.error && <p className="small">{r.error}</p>}
            </div>
          ))}
          {results && selected && (
            <Link to={`/contacts/${selected.id}`} className="small">See {selected.firstName}'s history</Link>
          )}
        </section>
      </div>
    </>
  )
}
