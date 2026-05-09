import {
  createContext,
  useCallback,
  useContext,
  useEffect,
  useMemo,
  useState,
  type ReactNode,
} from 'react'
import * as authApi from '../api/authApi'
import type { CurrentUserDto } from '../api/authApi'
import { getStoredToken, setStoredToken } from '../../../shared/api/http'

type AuthState = {
  token: string | null
  user: CurrentUserDto | null
  loading: boolean
  login: (email: string, password: string) => Promise<void>
  register: (body: authApi.RegisterBody) => Promise<void>
  logout: () => void
  refreshUser: () => Promise<void>
}

const AuthContext = createContext<AuthState | null>(null)

export function AuthProvider({ children }: { children: ReactNode }) {
  const [token, setToken] = useState<string | null>(() => getStoredToken())
  const [user, setUser] = useState<CurrentUserDto | null>(null)
  const [loading, setLoading] = useState(true)

  const refreshUser = useCallback(async () => {
    const t = getStoredToken()
    if (!t) {
      setUser(null)
      return
    }
    const me = await authApi.getCurrentUser()
    setUser(me)
  }, [])

  useEffect(() => {
    ;(async () => {
      try {
        if (token) await refreshUser()
        else setUser(null)
      } catch {
        setStoredToken(null)
        setToken(null)
        setUser(null)
      } finally {
        setLoading(false)
      }
    })()
  }, [token, refreshUser])

  const login = useCallback(async (email: string, password: string) => {
    const res = await authApi.login({ email, password })
    setStoredToken(res.access_token)
    setToken(res.access_token)
    await refreshUser()
  }, [refreshUser])

  const register = useCallback(async (body: authApi.RegisterBody) => {
    const res = await authApi.register(body)
    setStoredToken(res.access_token)
    setToken(res.access_token)
    await refreshUser()
  }, [refreshUser])

  const logout = useCallback(() => {
    setStoredToken(null)
    setToken(null)
    setUser(null)
  }, [])

  const value = useMemo(
    () => ({ token, user, loading, login, register, logout, refreshUser }),
    [token, user, loading, login, register, logout, refreshUser],
  )

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>
}

export function useAuth() {
  const ctx = useContext(AuthContext)
  if (!ctx) throw new Error('useAuth must be used within AuthProvider')
  return ctx
}
