import { http } from '../../../shared/api/http'

export type NotificationLogDto = {
  id: string
  type: string
  recipient: string
  subject: string
  status: string
  sentAt: string
}

export type InAppNotificationDto = {
  id: string
  title: string
  body: string
  category: string
  isRead: boolean
  createdAt: string
}

export type PagedInAppNotificationsDto = {
  items: InAppNotificationDto[]
  total: number
  page: number
  pageSize: number
  unreadCount: number
}

export async function listNotificationLogs() {
  const { data } = await http.get<NotificationLogDto[]>('/gw/notifications/logs')
  return data
}

export async function createNotificationLog(body: {
  type: string
  recipient: string
  subject: string
  status: string
}) {
  return http.post<{ id: string }>('/gw/notifications/logs', body)
}

export async function updateNotificationLog(
  id: string,
  body: { type: string; recipient: string; subject: string; status: string },
) {
  return http.put(`/gw/notifications/logs/${id}`, body)
}

export async function deleteNotificationLog(id: string) {
  return http.delete(`/gw/notifications/logs/${id}`)
}

export async function getMyNotifications(params?: {
  unreadOnly?: boolean
  page?: number
  pageSize?: number
}) {
  const { data } = await http.get<PagedInAppNotificationsDto>('/gw/notifications/me', { params })
  return data
}

export async function getMyUnreadCount() {
  const { data } = await http.get<{ count: number }>('/gw/notifications/me/unread-count')
  return data.count
}

export async function markNotificationRead(id: string) {
  return http.patch(`/gw/notifications/${id}/read`)
}
