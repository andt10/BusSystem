import { http } from '../../../shared/api/http'

export type UserDto = {
  id: string
  email: string
  displayName: string | null
  roles: string[]
}

export async function listUsers() {
  const { data } = await http.get<UserDto[]>('/gw/identity/users')
  return data
}

export async function updateUser(id: string, body: { displayName: string | null; role: string }) {
  return http.put(`/gw/identity/users/${id}`, body)
}

export async function deleteUser(id: string) {
  return http.delete(`/gw/identity/users/${id}`)
}
