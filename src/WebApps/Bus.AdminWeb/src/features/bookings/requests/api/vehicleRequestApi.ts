import { http } from '../../../../shared/api/http'

export type VehicleTypeEnum = 0 | 1 | 2

export type VehicleRequestStatus =
  | 'Pending'
  | 'ApprovedByManager'
  | 'AssignedVehicle'
  | 'Completed'
  | 'Rejected'

export type VehicleRequestTimelineStep = {
  status: VehicleRequestStatus
  label: string
  isCompleted: boolean
  isCurrent: boolean
  occurredAt: string | null
}

export type VehicleRequestDto = {
  id: string
  requestedByUserId: string
  vehicleType: VehicleTypeEnum
  quantity: number
  dateNeeded: string
  purpose: string
  status: VehicleRequestStatus
  rejectionReason: string | null
  assignedVehicleId: string | null
  approvedByUserId: string | null
  createdAt: string
  approvedAt: string | null
  rejectedAt: string | null
  assignedAt: string | null
  completedAt: string | null
  timeline: VehicleRequestTimelineStep[]
}

export type VehicleRequestListResult = {
  items: VehicleRequestDto[]
  totalCount: number
  page: number
  pageSize: number
}

export async function listVehicleRequests(params?: {
  status?: VehicleRequestStatus
  page?: number
  pageSize?: number
}) {
  const { data } = await http.get<VehicleRequestListResult>('/gw/bookings/requests', { params })
  return data
}

export async function getVehicleRequest(id: string) {
  const { data } = await http.get<VehicleRequestDto>(`/gw/bookings/requests/${id}`)
  return data
}

export async function createVehicleRequest(body: {
  vehicleType: VehicleTypeEnum
  quantity: number
  dateNeeded: string
  purpose: string
}) {
  const { data } = await http.post<{ id: string }>('/gw/bookings/requests', body)
  return data
}

export async function updateVehicleRequest(
  id: string,
  body: {
    vehicleType: VehicleTypeEnum
    quantity: number
    dateNeeded: string
    purpose: string
  },
) {
  return http.put(`/gw/bookings/requests/${id}`, body)
}

export async function deleteVehicleRequest(id: string) {
  return http.delete(`/gw/bookings/requests/${id}`)
}

export async function approveVehicleRequest(id: string) {
  return http.post(`/gw/bookings/requests/${id}/approve`)
}

export async function rejectVehicleRequest(id: string, reason?: string) {
  return http.post(`/gw/bookings/requests/${id}/reject`, { reason: reason ?? null })
}

export async function assignVehicleToRequest(id: string, vehicleId: string) {
  return http.post(`/gw/bookings/requests/${id}/assign-vehicle`, { vehicleId })
}

export async function completeVehicleRequest(id: string) {
  return http.post(`/gw/bookings/requests/${id}/complete`)
}
