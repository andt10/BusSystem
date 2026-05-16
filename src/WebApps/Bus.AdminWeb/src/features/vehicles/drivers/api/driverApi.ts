import { http } from '../../../../shared/api/http'

export type DriverStatus = 0 | 1 | 2

export type DriverDto = {
  id: string
  fullName: string
  licenseNumber: string
  phone: string
  status: DriverStatus
}

export const driverStatusLabels: Record<DriverStatus, string> = {
  0: 'Hoạt động',
  1: 'Ngừng',
  2: 'Nghỉ phép',
}

export async function listDrivers(status?: DriverStatus) {
  const { data } = await http.get<DriverDto[]>('/gw/vehicles/drivers', { params: { status } })
  return data
}

export async function listAvailableDrivers(date: string) {
  const { data } = await http.get<DriverDto[]>('/gw/vehicles/drivers/available', { params: { date } })
  return data
}

export async function createDriver(body: { fullName: string; licenseNumber: string; phone: string }) {
  return http.post<{ id: string }>('/gw/vehicles/drivers', body)
}

export async function updateDriver(
  id: string,
  body: { fullName: string; licenseNumber: string; phone: string; status: DriverStatus },
) {
  return http.put(`/gw/vehicles/drivers/${id}`, body)
}

export async function deleteDriver(id: string) {
  return http.delete(`/gw/vehicles/drivers/${id}`)
}
