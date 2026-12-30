import { createApiClient, queryPath } from '../../shared/apiClient.js'

const { request } = createApiClient(import.meta.env)

export const startSession = body => request('/chat/start', { method: 'POST', body })
export const getSession = options => request('/chat/session', options)
export const getMessages = (afterId, options) => request(queryPath('/chat/messages', { afterId }), options)
export const sendMessage = body => request('/chat/message', { method: 'POST', body })
