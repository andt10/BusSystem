import { App, Button, Card, DatePicker, Form, Input, InputNumber, Select, Space, Typography } from 'antd'
import dayjs from 'dayjs'
import { useState } from 'react'
import * as api from '../api/billingApi'
import { apiErrorMessage } from '../../../shared/api/http'

const DEMO_SUPPLIER = '11111111-1111-1111-1111-111111111111'

const routeTypeOptions = [
  { value: 0, label: 'Daily' },
  { value: 1, label: 'OT' },
  { value: 2, label: 'ShuttleBus' },
]

const vehicleTypeOptions = [
  { value: 0, label: 'StandardBus' },
  { value: 1, label: 'MiniBus' },
  { value: 2, label: 'Van' },
]

export function BillingPage() {
  const { message } = App.useApp()
  const [lastPeriodId, setLastPeriodId] = useState<string>('')
  const [total, setTotal] = useState<number | null>(null)

  return (
    <Space direction="vertical" style={{ width: '100%' }} size="large">
      <Typography.Paragraph type="secondary" style={{ marginBottom: 0 }}>
        Gọi qua API Gateway (JWT). Supplier demo từ Vehicle seed:{' '}
        <Typography.Text code>{DEMO_SUPPLIER}</Typography.Text>
      </Typography.Paragraph>

      <Card title="Mở kỳ thanh toán">
        <Form
          layout="vertical"
          style={{ maxWidth: 400 }}
          initialValues={{
            year: new Date().getFullYear(),
            month: new Date().getMonth() + 1,
            supplierId: DEMO_SUPPLIER,
          }}
          onFinish={async (v: { year: number; month: number; supplierId: string }) => {
            try {
              const res = await api.openBillingPeriod(v)
              const id = res.data.id
              setLastPeriodId(id)
              message.success(`Đã mở kỳ. PeriodId: ${id}`)
            } catch (e) {
              message.error(apiErrorMessage(e))
            }
          }}
        >
          <Form.Item name="year" label="Năm" rules={[{ required: true }]}>
            <InputNumber min={2000} max={2100} style={{ width: '100%' }} />
          </Form.Item>
          <Form.Item name="month" label="Tháng" rules={[{ required: true }]}>
            <InputNumber min={1} max={12} style={{ width: '100%' }} />
          </Form.Item>
          <Form.Item name="supplierId" label="SupplierId (Guid)" rules={[{ required: true }]}>
            <Input />
          </Form.Item>
          <Button type="primary" htmlType="submit">
            Mở kỳ
          </Button>
        </Form>
      </Card>

      <Card title="Thêm dòng chuyến vào kỳ" key={lastPeriodId || 'none'}>
        <Form
          layout="vertical"
          style={{ maxWidth: 520 }}
          initialValues={{
            periodId: lastPeriodId,
            routeType: 0,
            vehicleType: 0,
            tripDate: dayjs(),
            distanceKm: 0,
          }}
          onFinish={async (v: {
            periodId: string
            routeId: string
            vehicleId: string
            tripDate: dayjs.Dayjs
            routeType: api.RouteTypeEnum
            distanceKm: number
            vehicleType: api.VehicleTypeEnum
          }) => {
            try {
              await api.addBillingLine(v.periodId, {
                routeId: v.routeId,
                vehicleId: v.vehicleId,
                tripDate: v.tripDate.format('YYYY-MM-DD'),
                routeType: v.routeType,
                distanceKm: v.distanceKm,
                vehicleType: v.vehicleType,
              })
              message.success('Đã thêm dòng')
            } catch (e) {
              message.error(apiErrorMessage(e))
            }
          }}
        >
          <Form.Item name="periodId" label="PeriodId" rules={[{ required: true }]}>
            <Input placeholder="Guid kỳ thanh toán" />
          </Form.Item>
          <Form.Item name="routeId" label="RouteId" rules={[{ required: true }]}>
            <Input placeholder="Guid tuyến" />
          </Form.Item>
          <Form.Item name="vehicleId" label="VehicleId" rules={[{ required: true }]}>
            <Input placeholder="Guid phương tiện (cần có trong DB)" />
          </Form.Item>
          <Form.Item name="tripDate" label="Ngày chuyến" rules={[{ required: true }]}>
            <DatePicker style={{ width: '100%' }} format="YYYY-MM-DD" />
          </Form.Item>
          <Form.Item name="routeType" label="Loại tuyến (billing)" rules={[{ required: true }]}>
            <Select options={routeTypeOptions} />
          </Form.Item>
          <Form.Item name="distanceKm" label="Khoảng cách (km)" rules={[{ required: true }]}>
            <InputNumber min={0} step={0.1} style={{ width: '100%' }} />
          </Form.Item>
          <Form.Item name="vehicleType" label="Loại xe" rules={[{ required: true }]}>
            <Select options={vehicleTypeOptions} />
          </Form.Item>
          <Button type="primary" htmlType="submit">
            Thêm dòng
          </Button>
        </Form>
      </Card>

      <Card title="Tính tổng kỳ">
        <Form
          layout="inline"
          onFinish={async (v: { periodId: string }) => {
            try {
              const r = await api.calculateBillingPeriod(v.periodId)
              setTotal(r.totalCostVnd)
              message.success('Đã tính')
            } catch (e) {
              message.error(apiErrorMessage(e))
            }
          }}
        >
          <Form.Item name="periodId" rules={[{ required: true }]} style={{ flex: 1, minWidth: 280 }}>
            <Input placeholder="PeriodId" />
          </Form.Item>
          <Form.Item>
            <Button type="primary" htmlType="submit">
              Tính tổng
            </Button>
          </Form.Item>
        </Form>
        {total !== null && (
          <Typography.Title level={4} style={{ marginTop: 16 }}>
            Tổng chi phí: {total.toLocaleString('vi-VN')} ₫
          </Typography.Title>
        )}
      </Card>
    </Space>
  )
}
