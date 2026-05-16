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
  phoneNumber: string | null
  roles: string[]
}

export type UpdateProfileBody = {
  displayName?: string | null
  phoneNumber?: string | null
}

export type ChangePasswordBody = {
  currentPassword: string
  newPassword: string
}

export type ForgotPasswordBody = {
  email: string
}

export type ResetPasswordBody = {
  email: string
  token: string
  newPassword: string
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

export async function getProfile() {
  const { data } = await http.get<CurrentUserDto>('/gw/identity/profile')
  return data
}

export async function updateProfile(body: UpdateProfileBody) {
  const { data } = await http.put<CurrentUserDto>('/gw/identity/profile', body)
  return data
}

export async function changePassword(body: ChangePasswordBody) {
  await http.post('/gw/identity/change-password', body)
}

export async function forgotPassword(body: ForgotPasswordBody) {
  await http.post('/gw/identity/forgot-password', body)
}

export async function resetPassword(body: ResetPasswordBody) {
  await http.post('/gw/identity/reset-password', body)
}

export async function registerUser(body: Omit<RegisterBody, 'role'>) {
  return register({ ...body, role: 'User' })
}
