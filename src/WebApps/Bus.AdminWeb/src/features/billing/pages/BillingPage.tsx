import { App, Button, Card, DatePicker, Form, Input, InputNumber, Select, Space, Table, Typography } from 'antd'
import dayjs from 'dayjs'
import { useCallback, useEffect, useState } from 'react'
import * as api from '../api/billingApi'
import type { BillingPeriodSummary } from '../api/billingApi'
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
  const [periods, setPeriods] = useState<BillingPeriodSummary[]>([])
  const [exportingId, setExportingId] = useState<string | null>(null)

  const loadPeriods = useCallback(async () => {
    setPeriods(await api.listBillingPeriods())
  }, [])

  useEffect(() => {
    void loadPeriods()
  }, [loadPeriods])

  return (
    <Space direction="vertical" style={{ width: '100%' }} size="large">
      <Card title="Danh sách kỳ thanh toán">
        <Table
          rowKey="id"
          dataSource={periods}
          size="small"
          columns={[
            { title: 'Kỳ', render: (_, r) => `${r.month}/${r.year}` },
            { title: 'Trạng thái', dataIndex: 'status' },
            { title: 'Tổng (VND)', dataIndex: 'totalCostVnd' },
            {
              title: 'Thao tác',
              render: (_, r) => (
                <Space wrap>
                  <Button
                    size="small"
                    onClick={() => {
                      setLastPeriodId(r.id)
                      message.info(`Đã chọn kỳ ${r.id}`)
                    }}
                  >
                    Chọn
                  </Button>
                  <Button
                    size="small"
                    loading={exportingId === r.id}
                    onClick={async () => {
                      setExportingId(r.id)
                      try {
                        await api.exportBillingPeriodPdf(r.id)
                        message.success('Đã tải PDF kỳ thanh toán')
                      } catch (e) {
                        message.error(apiErrorMessage(e, 'Xuất PDF thất bại'))
                      } finally {
                        setExportingId(null)
                      }
                    }}
                  >
                    Xuất PDF
                  </Button>
                  {r.status === 'Draft' && (
                    <Button
                      size="small"
                      danger
                      onClick={async () => {
                        await api.deleteBillingPeriod(r.id)
                        message.success('Đã xóa kỳ')
                        await loadPeriods()
                      }}
                    >
                      Xóa
                    </Button>
                  )}
                  {r.status === 'Calculated' && (
                    <Button
                      size="small"
                      onClick={async () => {
                        await api.approveBillingPeriod(r.id)
                        message.success('Đã duyệt')
                        await loadPeriods()
                      }}
                    >
                      Duyệt
                    </Button>
                  )}
                  {r.status === 'Approved' && (
                    <Button
                      size="small"
                      onClick={async () => {
                        await api.closeBillingPeriod(r.id)
                        message.success('Đã đóng kỳ')
                        await loadPeriods()
                      }}
                    >
                      Đóng
                    </Button>
                  )}
                </Space>
              ),
            },
          ]}
        />
      </Card>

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
              await loadPeriods()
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
              await loadPeriods()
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
