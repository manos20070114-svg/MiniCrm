import { request } from './client.js'

export const getContacts = (page, pageSize, searchText) => {
  const params = new URLSearchParams({ page, pageSize })
  if (searchText) params.set('searchText', searchText)
  return request(`/contacts?${params}`) // -> { totalCount, items }
}

export const getContact = (id) => request(`/contacts/${id}`)
export const createContact = (contact) => request('/contacts', { method: 'POST', body: contact }) // -> the new id
export const updateContact = (id, contact) => request(`/contacts/${id}`, { method: 'PUT', body: { id, ...contact } })
export const deleteContact = (id) => request(`/contacts/${id}`, { method: 'DELETE' })
