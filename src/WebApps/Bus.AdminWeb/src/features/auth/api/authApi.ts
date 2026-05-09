import { http } from '../../../shared/api/http'

export type LoginBody = { email: string; password: string }

export type RegisterBody = {
  email: string
  password: string
  displayName?: string | null
  role: string
}

export type TokenResponse = {
  access_token: string
  expires_in: number
  token_type: string
}

export type CurrentUserDto = {
  id: string
  email: string
  displayName: string | null
  roles: string[]
}

export async function login(body: LoginBody) {
  const { data } = await http.post<TokenResponse>('/gw/identity/login', body)
  return data
}

export async function register(body: RegisterBody) {
  const { data } = await http.post<TokenResponse>('/gw/identity/register', body)
  return data
}

export async function getCurrentUser() {
  const { data } = await http.get<CurrentUserDto>('/gw/identity/me')
  return data
}
