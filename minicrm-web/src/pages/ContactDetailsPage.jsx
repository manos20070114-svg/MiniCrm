import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { getContact } from '../api/contacts.js'
import { getHistory, channelLabel } from '../api/notifications.js'
import Icon from '../components/Icon.jsx'
import { PageHeader, Alert, Loading, Empty, StatusChip, formatTime } from '../components/ui.jsx'

export default function ContactDetailsPage() {
  const { id } = useParams()
  const [contact, setContact] = useState(null)
  const [history, setHistory] = useState(null)
  const [error, setError] = useState('')
  const [historyError, setHistoryError] = useState('')

  useEffect(() => {
    getContact(id).then(setContact).catch((err) => setError(err.status === 404 ? 'This contact does not exist (anymore).' : err.message))
    // History is separate: if Azurite is off, the contact still shows.
    getHistory(id).then(setHistory).catch((err) => setHistoryError(err.message))
  }, [id])

  if (error) return (<><BackLink /><Alert>{error}</Alert></>)
  if (!contact) return <Loading />

  return (
    <>
      <BackLink />
      <PageHeader title={`${contact.firstName} ${contact.lastName}`}>
        <Link className="btn btn-primary" to={`/send?contact=${contact.id}`}>
          <Icon name="send" size={16} /> Send notification
        </Link>
      </PageHeader>

      <section className="card card-pad info">
        <div className="info-item"><Icon name="mail" size={16} /><span>{contact.email}</span></div>
        <div className="info-item"><Icon name="phone" size={16} /><span className={contact.phoneNumber ? 'mono' : 'muted'}>{contact.phoneNumber ?? 'No phone number'}</span></div>
      </section>

      <section className="card">
        <div className="card-pad"><h2>Notification history</h2></div>
        {historyError && <div className="card-pad"><Alert>{historyError}</Alert></div>}
        {!history && !historyError && <div className="card-pad"><Loading /></div>}
        {history && history.length === 0 && <Empty title="Nothing sent yet">Notifications you send to this contact appear here.</Empty>}
        {history && history.length > 0 && (
          <div className="table-wrap">
            <table className="table">
              <thead>
                <tr>
                  <th scope="col">Time</th>
                  <th scope="col">Channel</th>
                  <th scope="col">Status</th>
                  <th scope="col">Provider</th>
                  <th scope="col">Reason</th>
                </tr>
              </thead>
              <tbody>
                {history.map((h, i) => (
                  <tr key={i}>
                    <td className="mono">{formatTime(h.sentAtUtc)}</td>
                    <td>{channelLabel(h.channel)}</td>
                    <td><StatusChip status={h.status} /></td>
                    <td className="muted">{h.provider}</td>
                    <td className="muted">{h.error ?? ''}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </section>
    </>
  )
}

function BackLink() {
  return <Link to="/contacts" className="back"><Icon name="back" size={16} /> All contacts</Link>
}
