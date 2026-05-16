import { App, DatePicker, Form, InputNumber, Modal, Select } from 'antd'
import { useEffect, useState } from 'react'
import * as fleetApi from '../../../vehicles/fleet/api/fleetApi'
import * as driverApi from '../../../vehicles/drivers/api/driverApi'
import type { BookingDto } from '../api/bookingsAdminApi'
import * as bookingsApi from '../api/bookingsAdminApi'
import { apiErrorMessage } from '../../../../shared/api/http'

type Props = {
  booking: BookingDto | null
  open: boolean
  onClose: () => void
  onSuccess: () => void
}

export function AssignBookingModal({ booking, open, onClose, onSuccess }: Props) {
  const { message } = App.useApp()
  const [form] = Form.useForm()
  const [vehicles, setVehicles] = useState<fleetApi.VehicleDto[]>([])
  const [drivers, setDrivers] = useState<driverApi.DriverDto[]>([])

  useEffect(() => {
    if (!open || !booking) return
    void (async () => {
      const [v, d] = await Promise.all([
        fleetApi.listFleet({ status: 0 }),
        driverApi.listAvailableDrivers(booking.travelDate),
      ])
      setVehicles(v)
      setDrivers(d)
      form.setFieldsValue({
        vehicleId: booking.vehicleId ?? undefined,
        driverId: booking.driverId ?? undefined,
        priceVnd: booking.priceVnd ?? 0,
      })
    })()
  }, [open, booking, form])

  return (
    <Modal
      title="Phân công xe & tài xế"
      open={open}
      onCancel={onClose}
      onOk={() => form.submit()}
      destroyOnHidden
    >
      <Form
        form={form}
        layout="vertical"
        onFinish={async (v) => {
          if (!booking) return
          try {
            await bookingsApi.assignBooking(booking.id, {
              vehicleId: v.vehicleId,
              driverId: v.driverId,
              tripId: v.tripId ?? null,
              priceVnd: v.priceVnd,
              actualDepartureAt: v.actualDepartureAt?.toISOString() ?? null,
            })
            message.success('Đã phân công')
            onSuccess()
            onClose()
          } catch (e) {
            message.error(apiErrorMessage(e))
          }
        }}
      >
        <Form.Item name="vehicleId" label="Xe" rules={[{ required: true }]}>
          <Select
            options={vehicles.map((x) => ({ value: x.id, label: x.plateNumber }))}
            showSearch
            optionFilterProp="label"
          />
        </Form.Item>
        <Form.Item name="driverId" label="Tài xế" rules={[{ required: true }]}>
          <Select
            options={drivers.map((x) => ({ value: x.id, label: `${x.fullName} (${x.phone})` }))}
            showSearch
            optionFilterProp="label"
          />
        </Form.Item>
        <Form.Item name="priceVnd" label="Giá (VND)" rules={[{ required: true }]}>
          <InputNumber min={0} style={{ width: '100%' }} />
        </Form.Item>
        <Form.Item name="actualDepartureAt" label="Giờ xuất phát thực tế">
          <DatePicker showTime style={{ width: '100%' }} />
        </Form.Item>
      </Form>
    </Modal>
  )
}
