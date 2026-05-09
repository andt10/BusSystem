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

export async function listRoutes(page: number, pageSize: number) {
  const { data } = await http.get<PagedRoutes>('/gw/routes', { params: { page, pageSize } })
  return data
}

export async function createRoute(body: { name: string; routeType: RouteTypeEnum; distanceKm: number }) {
  return http.post<{ id: string }>('/gw/routes', body)
}
