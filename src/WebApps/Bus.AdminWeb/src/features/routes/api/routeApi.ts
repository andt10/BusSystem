import { http } from '../../../shared/api/http'

export type RouteRow = {
  id: string
  name: string
  routeType: string
  distanceKm: number
  createdAt: string
}

export type PagedRoutes = {
  items: RouteRow[]
  page: number
  pageSize: number
  totalCount: number
}

export type RouteTypeEnum = 0 | 1 | 2

const routeTypeFromLabel: Record<string, RouteTypeEnum> = {
  Daily: 0,
  OT: 1,
  ShuttleBus: 2,
}

export function parseRouteType(value: string): RouteTypeEnum {
  return routeTypeFromLabel[value] ?? 0
}

export async function listRoutes(page: number, pageSize: number) {
  const { data } = await http.get<PagedRoutes>('/gw/routes', { params: { page, pageSize } })
  return data
}

export async function getRoute(id: string) {
  const { data } = await http.get<RouteRow>(`/gw/routes/${id}`)
  return data
}

export async function createRoute(body: { name: string; routeType: RouteTypeEnum; distanceKm: number }) {
  return http.post<{ id: string }>('/gw/routes', body)
}

export async function updateRoute(
  id: string,
  body: { name: string; routeType: RouteTypeEnum; distanceKm: number },
) {
  return http.put(`/gw/routes/${id}`, body)
}

export async function deleteRoute(id: string) {
  return http.delete(`/gw/routes/${id}`)
}
