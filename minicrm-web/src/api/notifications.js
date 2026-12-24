import { request } from './client.js'

// Must match ChannelType in MiniCrm.Domain (the API sends and accepts the names).
export const CHANNELS = ['Email', 'Sms', 'Viber', 'Webhook']

// How a channel name is shown to people ("Sms" -> "SMS").
export const channelLabel = (channel) => (channel === 'Sms' ? 'SMS' : channel)

export const sendNotification = (command) => request('/notifications', { method: 'POST', body: command })
export const getHistory = (contactId) => request(`/notifications/${contactId}`)

// Lesson 14: GET /api/metrics. Until it exists, the dashboard shows a friendly message.
export const getMetrics = () => request('/metrics')
