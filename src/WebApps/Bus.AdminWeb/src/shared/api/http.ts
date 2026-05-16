import axios, { type AxiosError } from 'axios'

const TOKEN_KEY = 'bus_access_token'

export function getStoredToken(): string | null {
  return localStorage.getItem(TOKEN_KEY)
}

export function setStoredToken(token: string | null) {
  if (token) localStorage.setItem(TOKEN_KEY, token)
  else localStorage.removeItem(TOKEN_KEY)
}

const baseURL = import.meta.env.VITE_API_BASE ?? 'http://localhost:5000'

export const http = axios.create({
  baseURL,
  headers: { 'Content-Type': 'application/json' },
})

http.interceptors.request.use((config) => {
  const t = getStoredToken()
  if (t) {
    config.headers.Authorization = `Bearer ${t}`
  }
  return config
})

http.interceptors.response.use(
  (r) => r,
  (err: AxiosError) => {
    if (err.response?.status === 401) {
      setStoredToken(null)
      const path = window.location.pathname
      const publicAuth =
        path.startsWith('/login') ||
        path.startsWith('/register') ||
        path.startsWith('/forgot-password') ||
        path.startsWith('/reset-password')
      if (!publicAuth) {
        window.location.assign('/login')
      }
    }
    return Promise.reject(err)
  },
)

export function apiErrorMessage(err: unknown, fallback = 'Có lỗi xảy ra'): string {
  if (axios.isAxiosError(err)) {
    const data = err.response?.data as Record<string, unknown> | undefined
    if (data && typeof data === 'object') {
      if (typeof data.title === 'string') return data.title
      const errors = data.errors as Record<string, string[]> | undefined
      if (errors) {
        const first = Object.values(errors).flat()[0]
        if (first) return first
      }
      const arr = data.errors as string[] | undefined
      if (Array.isArray(arr) && arr[0]) return arr[0]
    }
    if (err.message) return err.message
  }
  return fallback
}
