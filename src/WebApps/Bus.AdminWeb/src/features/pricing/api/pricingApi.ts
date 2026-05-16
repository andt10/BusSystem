import { http } from '../../../shared/api/http'

export type RouteTypeEnum = 0 | 1 | 2
export type VehicleTypeEnum = 0 | 1 | 2

export type FuelPriceDto = {
  id: string
  date: string
  pricePerLiter: number
  fuelType: string
  source: string
  createdAt: string
}

export type PricingRuleDto = {
  id: string
  name: string
  supplierId: string | null
  routeType: RouteTypeEnum | null
  vehicleType: VehicleTypeEnum
  minDistanceKm: number | null
  maxDistanceKm: number | null
  ratePerKmVnd: number
  fuelAdjustmentCoefficient: number
  effectiveFrom: string
  effectiveTo: string | null
}

export type PricingQuoteDto = {
  distanceKm: number
  ratePerKmVnd: number
  fuelAdjustmentCoefficient: number
  estimatedCostVnd: number
  fuelPrice: FuelPriceDto | null
  appliedRule: PricingRuleDto
}

const routeTypeLabels: Record<RouteTypeEnum, string> = {
  0: 'Daily',
  1: 'OT',
  2: 'ShuttleBus',
}

const vehicleTypeLabels: Record<VehicleTypeEnum, string> = {
  0: 'StandardBus',
  1: 'MiniBus',
  2: 'Van',
}

export function routeTypeLabel(v: RouteTypeEnum | null) {
  return v === null ? 'Mọi loại' : routeTypeLabels[v]
}

export function vehicleTypeLabel(v: VehicleTypeEnum) {
  return vehicleTypeLabels[v]
}

export async function listFuelPrices() {
  const { data } = await http.get<FuelPriceDto[]>('/gw/pricing/fuel-prices')
  return data
}

export async function createFuelPrice(body: {
  date: string
  pricePerLiter: number
  fuelType: string
  source: string
}) {
  const { data } = await http.post<{ id: string }>('/gw/pricing/fuel-prices', body)
  return data
}

export async function deleteFuelPrice(id: string) {
  await http.delete(`/gw/pricing/fuel-prices/${id}`)
}

export async function listPricingRules() {
  const { data } = await http.get<PricingRuleDto[]>('/gw/pricing/rules')
  return data
}

export async function createPricingRule(body: {
  name: string
  supplierId?: string | null
  routeType?: RouteTypeEnum | null
  vehicleType: VehicleTypeEnum
  minDistanceKm?: number | null
  maxDistanceKm?: number | null
  ratePerKmVnd: number
  fuelAdjustmentCoefficient: number
  effectiveFrom: string
  effectiveTo?: string | null
}) {
  const { data } = await http.post<{ id: string }>('/gw/pricing/rules', body)
  return data
}

export async function updatePricingRule(
  id: string,
  body: {
    name: string
    supplierId?: string | null
    routeType?: RouteTypeEnum | null
    vehicleType: VehicleTypeEnum
    minDistanceKm?: number | null
    maxDistanceKm?: number | null
    ratePerKmVnd: number
    fuelAdjustmentCoefficient: number
    effectiveFrom: string
    effectiveTo?: string | null
  },
) {
  await http.put(`/gw/pricing/rules/${id}`, body)
}

export async function deletePricingRule(id: string) {
  await http.delete(`/gw/pricing/rules/${id}`)
}

export async function getQuote(body: {
  supplierId?: string | null
  routeType: RouteTypeEnum
  vehicleType: VehicleTypeEnum
  distanceKm: number
  asOf?: string
}) {
  const { data } = await http.post<PricingQuoteDto>('/gw/pricing/quote', body)
  return data
}
