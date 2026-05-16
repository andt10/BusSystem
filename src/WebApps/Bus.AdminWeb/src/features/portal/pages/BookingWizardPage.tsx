import { App, Button, Card, DatePicker, Descriptions, Form, Input, InputNumber, Select, Space, Steps, Typography } from 'antd'
import dayjs, { type Dayjs } from 'dayjs'
import { useCallback, useEffect, useMemo, useState } from 'react'
import { useNavigate, useSearchParams } from 'react-router-dom'
import { useAuth } from '../../auth/hooks/AuthContext'
import * as routeApi from '../../routes/api/routeApi'
import type { RouteRow } from '../../routes/api/routeApi'
import * as bookingApi from '../api/bookingApi'
import type { VehicleType } from '../api/bookingApi'
import { vehicleTypeLabel, vehicleTypeOptions } from '../utils/labels'
import { apiErrorMessage } from '../../../shared/api/http'

type WizardForm = {
  routeId: string
  vehicleType: VehicleType
  travelDate: Dayjs
  passengerCount: number
  contactName: string
  contactPhone?: string
}

export function BookingWizardPage() {
  const { message } = App.useApp()
  const navigate = useNavigate()
  const [params] = useSearchParams()
  const { user } = useAuth()
  const [step, setStep] = useState(0)
  const [route, setRoute] = useState<RouteRow | null>(null)
  const [submitting, setSubmitting] = useState(false)
  const [form] = Form.useForm<WizardForm>()

  const initialRouteId = params.get('routeId') ?? undefined
  const initialVehicle = Number(params.get('vehicleType') ?? '0') as VehicleType
  const initialDate = params.get('travelDate')

  const loadRoute = useCallback(async (id: string) => {
    try {
      setRoute(await routeApi.getRoute(id))
    } catch {
      message.error('Không tải được thông tin tuyến')
    }
  }, [message])

  useEffect(() => {
    form.setFieldsValue({
      routeId: initialRouteId,
      vehicleType: initialVehicle,
      travelDate: initialDate ? dayjs(initialDate) : dayjs().add(1, 'day'),
      passengerCount: 1,
      contactName: user?.displayName ?? user?.email ?? '',
    })
    if (initialRouteId) void loadRoute(initialRouteId)
  }, [form, initialRouteId, initialVehicle, initialDate, loadRoute, user])

  const onRouteChange = async (id: string) => {
    await loadRoute(id)
    setStep(0)
  }

  const summary = useMemo(() => {
    const v = form.getFieldsValue(true) as Partial<WizardForm>
    return {
      routeName: route?.name ?? '—',
      routeType: route?.routeType ?? '—',
      distanceKm: route?.distanceKm ?? 0,
      vehicleType: v.vehicleType ?? initialVehicle,
      travelDate: v.travelDate?.format('DD/MM/YYYY') ?? '—',
      passengerCount: v.passengerCount ?? 1,
    }
  }, [form, route, initialVehicle, step])

  const submit = async () => {
    try {
      const values = await form.validateFields()
      setSubmitting(true)
      const res = await bookingApi.createBooking({
        routeId: values.routeId,
        requestedVehicleType: values.vehicleType,
        travelDate: values.travelDate.format('YYYY-MM-DD'),
        passengerCount: values.passengerCount,
        passengers: [
          {
            fullName: values.contactName.trim(),
            phone: values.contactPhone?.trim() || null,
          },
        ],
      })
      message.success('Đã tạo yêu cầu đặt xe')
      navigate(`/portal/bookings/${res.id}`)
    } catch (e) {
      if (e && typeof e === 'object' && 'errorFields' in e) return
      message.error(apiErrorMessage(e, 'Không thể tạo booking'))
    } finally {
      setSubmitting(false)
    }
  }

  return (
    <Space direction="vertical" size="large" style={{ width: '100%' }}>
      <Typography.Title level={3} style={{ margin: 0 }}>
        Đặt xe mới
      </Typography.Title>
      <Steps
        current={step}
        items={[{ title: 'Tuyến' }, { title: 'Loại xe & ngày' }, { title: 'Xác nhận' }]}
      />
      <Card>
        <Form<WizardForm> form={form} layout="vertical">
          {step === 0 && (
            <Form.Item name="routeId" label="Chọn tuyến" rules={[{ required: true }]}>
              <RouteSelect onChange={onRouteChange} />
            </Form.Item>
          )}
          {step === 1 && (
            <>
              <Form.Item name="vehicleType" label="Loại xe" rules={[{ required: true }]}>
                <Select options={vehicleTypeOptions} />
              </Form.Item>
              <Form.Item name="travelDate" label="Ngày đi" rules={[{ required: true }]}>
                <DatePicker style={{ width: '100%' }} disabledDate={(d) => d && d < dayjs().startOf('day')} />
              </Form.Item>
              <Form.Item name="passengerCount" label="Số người" rules={[{ required: true, type: 'number', min: 1, max: 60 }]}>
                <InputNumber min={1} max={60} style={{ width: '100%' }} />
              </Form.Item>
            </>
          )}
          {step === 2 && (
            <>
              <Descriptions bordered column={1} size="small" style={{ marginBottom: 16 }}>
                <Descriptions.Item label="Tuyến">{summary.routeName}</Descriptions.Item>
                <Descriptions.Item label="Loại tuyến">{summary.routeType}</Descriptions.Item>
                <Descriptions.Item label="Khoảng cách">{summary.distanceKm} km</Descriptions.Item>
                <Descriptions.Item label="Loại xe">{vehicleTypeLabel(summary.vehicleType)}</Descriptions.Item>
                <Descriptions.Item label="Ngày đi">{summary.travelDate}</Descriptions.Item>
                <Descriptions.Item label="Số người">{summary.passengerCount}</Descriptions.Item>
              </Descriptions>
              <Form.Item name="contactName" label="Tên liên hệ" rules={[{ required: true, max: 200 }]}>
                <Input />
              </Form.Item>
              <Form.Item name="contactPhone" label="Số điện thoại">
                <Input />
              </Form.Item>
            </>
          )}
        </Form>
        <Space style={{ marginTop: 16 }}>
          {step > 0 && <Button onClick={() => setStep((s) => s - 1)}>Quay lại</Button>}
          {step < 2 && (
            <Button
              type="primary"
              onClick={async () => {
                const fields =
                  step === 0
                    ? (['routeId'] as const)
                    : (['vehicleType', 'travelDate', 'passengerCount'] as const)
                await form.validateFields([...fields])
                setStep((s) => s + 1)
              }}
            >
              Tiếp tục
            </Button>
          )}
          {step === 2 && (
            <Button type="primary" loading={submitting} onClick={() => void submit()}>
              Xác nhận đặt xe
            </Button>
          )}
        </Space>
      </Card>
    </Space>
  )
}

function RouteSelect({
  value,
  onChange,
}: {
  value?: string
  onChange?: (id: string) => void
}) {
  const [routes, setRoutes] = useState<RouteRow[]>([])
  useEffect(() => {
    void routeApi.listRoutes(1, 100).then((r) => setRoutes(r.items))
  }, [])
  return (
    <Select
      showSearch
      value={value}
      placeholder="Chọn tuyến"
      optionFilterProp="label"
      onChange={(id) => onChange?.(id)}
      options={routes.map((r) => ({
        value: r.id,
        label: `${r.name} (${r.routeType}, ${r.distanceKm} km)`,
      }))}
    />
  )
}
