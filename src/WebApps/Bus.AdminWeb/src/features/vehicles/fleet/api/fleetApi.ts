import { http } from '../../../../shared/api/http'

export type VehicleStatus = 0 | 1 | 2
export type MaintenanceType = 0 | 1 | 2 | 3 | 4 | 5 | 99
export type MaintenanceAlertLevel = 0 | 1 | 2

export type VehicleDto = {
  id: string
  plateNumber: string
  yearOfManufacture: number
  capacity: number
  status: VehicleStatus
  categoryId: string
  categoryName: string
  supplierId: string
  supplierName: string
  imagePath: string | null
  featureIds: string[]
  featureNames: string[]
  lastMaintenanceDate: string | null
  nextMaintenanceDue: string | null
  maintenanceAlert: MaintenanceAlertLevel
}

export type MaintenanceRecordDto = {
  id: string
  vehicleId: string
  serviceDate: string
  type: MaintenanceType
  costVnd: number
  notes: string | null
}

export const maintenanceTypeLabels: Record<MaintenanceType, string> = {
  0: 'Định kỳ',
  1: 'Thay dầu',
  2: 'Lốp xe',
  3: 'Phanh',
  4: 'Sửa chữa',
  5: 'Kiểm định',
  99: 'Khác',
}

export const vehicleStatusLabels: Record<VehicleStatus, string> = {
  0: 'Hoạt động',
  1: 'Bảo dưỡng',
  2: 'Ngừng',
}

export async function listFleet(params?: {
  categoryId?: string
  supplierId?: string
  status?: VehicleStatus
}) {
  const { data } = await http.get<VehicleDto[]>('/gw/vehicles/fleet', { params })
  return data
}

export async function getFleetVehicle(id: string) {
  const { data } = await http.get<VehicleDto>(`/gw/vehicles/fleet/${id}`)
  return data
}

export async function listMaintenance(vehicleId: string) {
  const { data } = await http.get<MaintenanceRecordDto[]>(
    `/gw/vehicles/fleet/${vehicleId}/maintenance`,
  )
  return data
}

export async function createMaintenance(
  vehicleId: string,
  body: {
    serviceDate: string
    type: MaintenanceType
    costVnd: number
    notes?: string | null
  },
) {
  return http.post<{ id: string }>(`/gw/vehicles/fleet/${vehicleId}/maintenance`, body)
}

export async function updateMaintenance(
  vehicleId: string,
  recordId: string,
  body: {
    serviceDate: string
    type: MaintenanceType
    costVnd: number
    notes?: string | null
  },
) {
  return http.put(`/gw/vehicles/fleet/${vehicleId}/maintenance/${recordId}`, body)
}

export async function deleteMaintenance(vehicleId: string, recordId: string) {
  return http.delete(`/gw/vehicles/fleet/${vehicleId}/maintenance/${recordId}`)
}
