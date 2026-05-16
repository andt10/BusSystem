import { SearchOutlined } from '@ant-design/icons'
import { App, Button, Card, Col, DatePicker, Form, Row, Select, Space, Typography } from 'antd'
import dayjs, { type Dayjs } from 'dayjs'
import { useCallback, useEffect, useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import * as routeApi from '../../routes/api/routeApi'
import type { RouteRow } from '../../routes/api/routeApi'
import { vehicleTypeOptions } from '../utils/labels'
import type { VehicleType } from '../api/bookingApi'

type SearchForm = {
  routeId?: string
  vehicleType: VehicleType
  travelDate: Dayjs
}

export function PortalHomePage() {
  const { message } = App.useApp()
  const navigate = useNavigate()
  const [routes, setRoutes] = useState<RouteRow[]>([])
  const [loading, setLoading] = useState(false)

  const loadRoutes = useCallback(async () => {
    setLoading(true)
    try {
      const r = await routeApi.listRoutes(1, 100)
      setRoutes(r.items)
    } catch {
      message.error('Không tải được danh sách tuyến')
    } finally {
      setLoading(false)
    }
  }, [message])

  useEffect(() => {
    void loadRoutes()
  }, [loadRoutes])

  const onSearch = (values: SearchForm) => {
    if (!values.routeId) {
      message.warning('Vui lòng chọn tuyến')
      return
    }
    const params = new URLSearchParams({
      routeId: values.routeId,
      vehicleType: String(values.vehicleType),
      travelDate: values.travelDate.format('YYYY-MM-DD'),
    })
    navigate(`/portal/book?${params.toString()}`)
  }

  return (
    <Space direction="vertical" size="large" style={{ width: '100%' }}>
      <div>
        <Typography.Title level={3} style={{ marginBottom: 4 }}>
          Đặt xe doanh nghiệp
        </Typography.Title>
        <Typography.Paragraph type="secondary">
          Chọn tuyến, loại xe và ngày đi. Xem{' '}
          <Link to="/portal/my-bookings">booking của tôi</Link> hoặc{' '}
          <Link to="/portal/history">lịch sử sử dụng xe</Link>.
        </Typography.Paragraph>
      </div>
      <Card title="Tìm kiếm chuyến">
        <Form<SearchForm>
          layout="vertical"
          initialValues={{ vehicleType: 0 as VehicleType, travelDate: dayjs().add(1, 'day') }}
          onFinish={onSearch}
        >
          <Row gutter={16}>
            <Col xs={24} md={10}>
              <Form.Item name="routeId" label="Tuyến" rules={[{ required: true, message: 'Chọn tuyến' }]}>
                <Select
                  showSearch
                  loading={loading}
                  placeholder="Chọn tuyến"
                  optionFilterProp="label"
                  options={routes.map((r) => ({
                    value: r.id,
                    label: `${r.name} (${r.routeType}, ${r.distanceKm} km)`,
                  }))}
                />
              </Form.Item>
            </Col>
            <Col xs={24} md={6}>
              <Form.Item name="vehicleType" label="Loại xe" rules={[{ required: true }]}>
                <Select options={vehicleTypeOptions} />
              </Form.Item>
            </Col>
            <Col xs={24} md={6}>
              <Form.Item name="travelDate" label="Ngày đi" rules={[{ required: true }]}>
                <DatePicker style={{ width: '100%' }} disabledDate={(d) => d && d < dayjs().startOf('day')} />
              </Form.Item>
            </Col>
            <Col xs={24} md={2} style={{ display: 'flex', alignItems: 'flex-end' }}>
              <Form.Item>
                <Button type="primary" htmlType="submit" icon={<SearchOutlined />} block>
                  Tìm
                </Button>
              </Form.Item>
            </Col>
          </Row>
        </Form>
      </Card>
    </Space>
  )
}
