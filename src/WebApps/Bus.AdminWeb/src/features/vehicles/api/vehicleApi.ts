import { http } from '../../../shared/api/http'

export type PricingTierDto = {
  id: string
  supplierId: string
  vehicleType: number
  ratePerKmVnd: number
  effectiveFrom: string
  effectiveTo: string | null
}

export type SupplierDto = {
  id: string
  name: string
  contractNo: string
  fuelAdjustmentCoefficient: number
  tiers: PricingTierDto[]
}

export async function listSuppliers() {
  const { data } = await http.get<SupplierDto[]>('/gw/vehicles/suppliers')
  return data
}

export async function createSupplier(body: {
  name: string
  contractNo: string
  fuelAdjustmentCoefficient: number
}) {
  return http.post<{ id: string }>('/gw/vehicles/suppliers', body)
}

export async function updateSupplier(
  id: string,
  body: { name: string; contractNo: string; fuelAdjustmentCoefficient: number },
) {
  return http.put(`/gw/vehicles/suppliers/${id}`, body)
}

export async function deleteSupplier(id: string) {
  return http.delete(`/gw/vehicles/suppliers/${id}`)
}

export async function createTier(
  supplierId: string,
  body: {
    vehicleType: number
    ratePerKmVnd: number
    effectiveFrom: string
    effectiveTo: string | null
  },
) {
  return http.post<{ id: string }>(`/gw/vehicles/suppliers/${supplierId}/tiers`, body)
}

export async function deleteTier(tierId: string) {
  return http.delete(`/gw/vehicles/suppliers/tiers/${tierId}`)
}
