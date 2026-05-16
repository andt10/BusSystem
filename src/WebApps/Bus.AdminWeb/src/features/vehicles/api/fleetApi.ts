import { http } from '../../../shared/api/http'

export type VehicleStatus = 0 | 1 | 2

export type VehicleCategoryDto = {
  id: string
  code: string
  name: string
  defaultCapacity: number
  description: string | null
}

export type VehicleFeatureDto = {
  id: string
  code: string
  name: string
}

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
}

export type UpsertCategoryBody = {
  code: string
  name: string
  defaultCapacity: number
  description?: string | null
}

export type UpsertFleetBody = {
  plateNumber: string
  yearOfManufacture: number
  capacity: number
  categoryId: string
  supplierId: string
  featureIds: string[]
}

export async function listCategories() {
  const { data } = await http.get<VehicleCategoryDto[]>('/gw/vehicles/categories')
  return data
}

export async function createCategory(body: UpsertCategoryBody) {
  return http.post<{ id: string }>('/gw/vehicles/categories', body)
}

export async function updateCategory(id: string, body: UpsertCategoryBody) {
  return http.put(`/gw/vehicles/categories/${id}`, body)
}

export async function deleteCategory(id: string) {
  return http.delete(`/gw/vehicles/categories/${id}`)
}

export async function listFeatures() {
  const { data } = await http.get<VehicleFeatureDto[]>('/gw/vehicles/fleet/features')
  return data
}

export async function listFleet(params?: {
  categoryId?: string
  supplierId?: string
  status?: VehicleStatus
}) {
  const { data } = await http.get<VehicleDto[]>('/gw/vehicles/fleet', { params })
  return data
}

export async function createFleet(body: UpsertFleetBody) {
  return http.post<{ id: string }>('/gw/vehicles/fleet', body)
}

export async function updateFleet(id: string, body: UpsertFleetBody) {
  return http.put(`/gw/vehicles/fleet/${id}`, body)
}

export async function deleteFleet(id: string) {
  return http.delete(`/gw/vehicles/fleet/${id}`)
}

export async function updateFleetStatus(id: string, status: VehicleStatus) {
  return http.patch(`/gw/vehicles/fleet/${id}/status`, { status })
}

export async function uploadFleetImage(id: string, file: File) {
  const form = new FormData()
  form.append('file', file)
  const { data } = await http.post<{ imagePath: string }>(`/gw/vehicles/fleet/${id}/image`, form, {
    headers: { 'Content-Type': 'multipart/form-data' },
  })
  return data
}

export function fleetImageUrl(imagePath: string | null | undefined) {
  if (!imagePath) return undefined
  return `/uploads/${imagePath}`
}
