import { App as AntApp, ConfigProvider } from 'antd'
import viVN from 'antd/locale/vi_VN'
import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom'
import { AuthProvider } from './features/auth/hooks/AuthContext'
import { LoginPage } from './features/auth/pages/LoginPage'
import { RegisterPage } from './features/auth/pages/RegisterPage'
import { RequireAuth } from './features/auth/components/RequireAuth'
import { AppLayout } from './layouts/AppLayout'
import { DashboardPage } from './features/dashboard/pages/DashboardPage'
import { LocationsPage } from './features/locations/pages/LocationsPage'
import { RoutesPage } from './features/routes/pages/RoutesPage'
import { BillingPage } from './features/billing/pages/BillingPage'

export default function App() {
  return (
    <ConfigProvider locale={viVN}>
      <AntApp>
        <AuthProvider>
          <BrowserRouter>
            <Routes>
              <Route path="/login" element={<LoginPage />} />
              <Route path="/register" element={<RegisterPage />} />
              <Route
                element={
                  <RequireAuth>
                    <AppLayout />
                  </RequireAuth>
                }
              >
                <Route path="/" element={<DashboardPage />} />
                <Route path="/locations" element={<LocationsPage />} />
                <Route path="/routes" element={<RoutesPage />} />
                <Route path="/billing" element={<BillingPage />} />
              </Route>
              <Route path="*" element={<Navigate to="/" replace />} />
            </Routes>
          </BrowserRouter>
        </AuthProvider>
      </AntApp>
    </ConfigProvider>
  )
}
