import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { getContacts, createContact, updateContact, deleteContact } from '../api/contacts.js'
import ContactForm from '../components/ContactForm.jsx'
import Icon from '../components/Icon.jsx'
import { PageHeader, Alert, Loading, Empty, Modal } from '../components/ui.jsx'

const PAGE_SIZE = 10

export default function ContactsPage() {
  const [search, setSearch] = useState('')
  const [query, setQuery] = useState('')      // the search that was actually sent
  const [page, setPage] = useState(1)
  const [data, setData] = useState(null)      // { totalCount, items }
  const [error, setError] = useState('')
  const [editing, setEditing] = useState(null) // null = closed, {} = new, contact = edit
  const [deleting, setDeleting] = useState(null)
  const [notice, setNotice] = useState('')
  const [reload, setReload] = useState(0)

  // Load the list whenever page, search or reload changes.
  useEffect(() => {
    let cancelled = false
    setError('')
    getContacts(page, PAGE_SIZE, query)
      .then((result) => { if (!cancelled) setData(result) })
      .catch((err) => { if (!cancelled) setError(err.message) })
    return () => { cancelled = true }
  }, [page, query, reload])

  // Wait a moment after typing before searching (fewer API calls).
  useEffect(() => {
    const timer = setTimeout(() => { setPage(1); setQuery(search.trim()) }, 300)
    return () => clearTimeout(timer)
  }, [search])

  const totalPages = data ? Math.max(1, Math.ceil(data.totalCount / PAGE_SIZE)) : 1

  async function save(values) {
    if (editing?.id) {
      await updateContact(editing.id, values)
      setNotice(`${values.firstName} ${values.lastName} was updated.`)
    } else {
      await createContact(values)
      setNotice(`${values.firstName} ${values.lastName} was added.`)
    }
    setEditing(null)
    setReload((n) => n + 1)
  }

  async function confirmDelete() {
    try {
      await deleteContact(deleting.id)
      setNotice(`${deleting.firstName} ${deleting.lastName} was deleted.`)
      setDeleting(null)
      setReload((n) => n + 1)
    } catch (err) {
      setError(err.message)
      setDeleting(null)
    }
  }

  return (
    <>
      <PageHeader title="Contacts">
        <label className="search">
          <Icon name="search" size={16} />
          <span className="sr-only">Search contacts</span>
          <input type="search" placeholder="Search name or email" value={search} onChange={(e) => setSearch(e.target.value)} />
        </label>
        <button type="button" className="btn btn-primary" onClick={() => setEditing({})}>
          <Icon name="plus" size={16} /> New contact
        </button>
      </PageHeader>

      <Alert kind="success">{notice}</Alert>
      <Alert>{error}</Alert>

      <section className="card">
        {!data && !error && <div className="card-pad"><Loading /></div>}
        {data && data.items.length === 0 && (
          <Empty title={query ? `No contacts match “${query}”` : 'No contacts yet'}>
            {query ? 'Try another name or email.' : 'Add your first contact with “New contact”.'}
          </Empty>
        )}
        {data && data.items.length > 0 && (
          <div className="table-wrap">
            <table className="table">
              <thead>
                <tr>
                  <th scope="col">Name</th>
                  <th scope="col">Email</th>
                  <th scope="col">Phone</th>
                  <th scope="col" className="right"><span className="sr-only">Actions</span></th>
                </tr>
              </thead>
              <tbody>
                {data.items.map((c) => (
                  <tr key={c.id}>
                    <th scope="row"><Link to={`/contacts/${c.id}`}>{c.firstName} {c.lastName}</Link></th>
                    <td>{c.email}</td>
                    <td className={c.phoneNumber ? 'mono' : 'muted'}>{c.phoneNumber ?? 'none'}</td>
                    <td className="right">
                      <div className="row-actions">
                        <button type="button" className="btn btn-ghost btn-icon" onClick={() => setEditing(c)} aria-label={`Edit ${c.firstName} ${c.lastName}`}>
                          <Icon name="edit" size={16} />
                        </button>
                        <button type="button" className="btn btn-ghost btn-icon btn-danger" onClick={() => setDeleting(c)} aria-label={`Delete ${c.firstName} ${c.lastName}`}>
                          <Icon name="trash" size={16} />
                        </button>
                      </div>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
        {data && data.totalCount > 0 && (
          <div className="pager">
            <span className="muted">{data.totalCount} contacts · page {page} of {totalPages}</span>
            <div className="pager-buttons">
              <button type="button" className="btn btn-ghost" disabled={page <= 1} onClick={() => setPage(page - 1)}>Previous</button>
              <button type="button" className="btn btn-ghost" disabled={page >= totalPages} onClick={() => setPage(page + 1)}>Next</button>
            </div>
          </div>
        )}
      </section>

      {editing && (
        <Modal title={editing.id ? 'Edit contact' : 'New contact'} onClose={() => setEditing(null)}>
          <ContactForm initial={editing} submitLabel={editing.id ? 'Save changes' : 'Add contact'}
            onSubmit={save} onCancel={() => setEditing(null)} />
        </Modal>
      )}

      {deleting && (
        <Modal title="Delete contact?" onClose={() => setDeleting(null)}>
          <p>Delete <strong>{deleting.firstName} {deleting.lastName}</strong>? This can't be undone.</p>
          <div className="form-actions">
            <button type="button" className="btn btn-ghost" onClick={() => setDeleting(null)}>Cancel</button>
            <button type="button" className="btn btn-danger-solid" onClick={confirmDelete}>Delete</button>
          </div>
        </Modal>
      )}
    </>
  )
}
