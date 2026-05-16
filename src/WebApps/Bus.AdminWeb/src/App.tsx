import { App as AntApp, ConfigProvider } from 'antd'
import viVN from 'antd/locale/vi_VN'
import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom'
import { AuthProvider } from './features/auth/hooks/AuthContext'
import { LoginPage } from './features/auth/pages/LoginPage'
import { RegisterPage } from './features/auth/pages/RegisterPage'
import { UserRegisterPage } from './features/auth/pages/UserRegisterPage'
import { ForgotPasswordPage } from './features/auth/pages/ForgotPasswordPage'
import { ResetPasswordPage } from './features/auth/pages/ResetPasswordPage'
import { ProfilePage } from './features/profile/pages/ProfilePage'
import { ChangePasswordPage } from './features/profile/pages/ChangePasswordPage'
import { RequireAuth } from './features/auth/components/RequireAuth'
import { AppLayout } from './layouts/AppLayout'
import { DashboardPage } from './features/dashboard/pages/DashboardPage'
import { LocationsPage } from './features/locations/pages/LocationsPage'
import { RoutesPage } from './features/routes/pages/RoutesPage'
import { BillingPage } from './features/billing/pages/BillingPage'
import { VehiclesPage } from './features/vehicles/pages/VehiclesPage'
import { FleetDetailPage } from './features/vehicles/fleet/pages/FleetDetailPage'
import { VehicleCategoriesPage } from './features/vehicles/categories/pages/VehicleCategoriesPage'
import { VehicleFleetPage } from './features/vehicles/fleet/pages/VehicleFleetPage'
import { UsersPage } from './features/users/pages/UsersPage'
import { NotificationsPage } from './features/notifications/pages/NotificationsPage'
import { SchedulingPage } from './features/scheduling/pages/SchedulingPage'
import { VehicleRequestsPage } from './features/bookings/requests/pages/VehicleRequestsPage'
import { BookingsAdminPage } from './features/bookings/admin/pages/BookingsAdminPage'
import { DriversPage } from './features/vehicles/drivers/pages/DriversPage'
import { VehicleUsagePage } from './features/vehicles/usage/pages/VehicleUsagePage'
import { DriverCalendarPage } from './features/vehicles/assignments/pages/DriverCalendarPage'
import { VehicleUsageReportPage } from './features/reports/pages/VehicleUsageReportPage'
import { BookingsReportPage } from './features/reports/pages/BookingsReportPage'
import { CostReportPage } from './features/reports/pages/CostReportPage'
import { AnnualReportPage } from './features/reports/pages/AnnualReportPage'
import { DemandReportPage } from './features/reports/pages/DemandReportPage'
import { PricingRulesPage } from './features/pricing/pages/PricingRulesPage'
import { FuelPricesPage } from './features/pricing/pages/FuelPricesPage'
import { PortalLayout } from './features/portal/layout/PortalLayout'
import { PortalHomePage } from './features/portal/pages/PortalHomePage'
import { BookingWizardPage } from './features/portal/pages/BookingWizardPage'
import { MyBookingsPage } from './features/portal/pages/MyBookingsPage'
import { BookingDetailPage } from './features/portal/pages/BookingDetailPage'
import { UsageHistoryPage } from './features/portal/history/pages/UsageHistoryPage'

export default function App() {
  return (
    <ConfigProvider locale={viVN}>
      <AntApp>
        <AuthProvider>
          <BrowserRouter>
            <Routes>
              <Route path="/login" element={<LoginPage />} />
              <Route path="/register" element={<RegisterPage />} />
              <Route path="/register/user" element={<UserRegisterPage />} />
              <Route path="/forgot-password" element={<ForgotPasswordPage />} />
              <Route path="/reset-password" element={<ResetPasswordPage />} />
              <Route
                element={
                  <RequireAuth>
                    <PortalLayout />
                  </RequireAuth>
                }
              >
                <Route path="/portal" element={<PortalHomePage />} />
                <Route path="/portal/book" element={<BookingWizardPage />} />
                <Route path="/portal/my-bookings" element={<MyBookingsPage />} />
                <Route path="/portal/bookings/:id" element={<BookingDetailPage />} />
                <Route path="/portal/history" element={<UsageHistoryPage />} />
              </Route>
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
                <Route path="/vehicles" element={<VehiclesPage />} />
                <Route path="/vehicles/fleet/:id" element={<FleetDetailPage />} />
                <Route path="/vehicles/categories" element={<VehicleCategoriesPage />} />
                <Route path="/vehicles/fleet" element={<VehicleFleetPage />} />
                <Route path="/vehicles/drivers" element={<DriversPage />} />
                <Route path="/vehicles/usage" element={<VehicleUsagePage />} />
                <Route path="/vehicles/assignments" element={<DriverCalendarPage />} />
                <Route path="/bookings/admin" element={<BookingsAdminPage />} />
                <Route path="/users" element={<UsersPage />} />
                <Route path="/notifications" element={<NotificationsPage />} />
                <Route path="/scheduling" element={<SchedulingPage />} />
                <Route path="/bookings/requests" element={<VehicleRequestsPage />} />
                <Route path="/pricing/rules" element={<PricingRulesPage />} />
                <Route path="/pricing/fuel" element={<FuelPricesPage />} />
                <Route path="/reports/vehicle-usage" element={<VehicleUsageReportPage />} />
                <Route path="/reports/bookings" element={<BookingsReportPage />} />
                <Route path="/reports/cost" element={<CostReportPage />} />
                <Route path="/reports/annual" element={<AnnualReportPage />} />
                <Route path="/reports/demand" element={<DemandReportPage />} />
                <Route path="/profile" element={<ProfilePage />} />
                <Route path="/profile/change-password" element={<ChangePasswordPage />} />
              </Route>
              <Route path="*" element={<Navigate to="/portal" replace />} />
            </Routes>
          </BrowserRouter>
        </AuthProvider>
      </AntApp>
    </ConfigProvider>
  )
}
