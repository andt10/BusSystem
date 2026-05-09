import { App, Button, Form, Input, InputNumber, Modal, Select, Space, Table } from 'antd'
import { useCallback, useEffect, useState } from 'react'
import * as api from '../api/routeApi'
import type { RouteRow } from '../api/routeApi'
import { apiErrorMessage } from '../../../shared/api/http'

const routeTypeOptions = [
  { value: 0, label: 'Daily' },
  { value: 1, label: 'OT' },
  { value: 2, label: 'ShuttleBus' },
]

export function RoutesPage() {
  const { message } = App.useApp()
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(10)
  const [total, setTotal] = useState(0)
  const [items, setItems] = useState<RouteRow[]>([])
  const [modal, setModal] = useState(false)

  const load = useCallback(async () => {
    const r = await api.listRoutes(page, pageSize)
    setItems(r.items)
    setTotal(r.totalCount)
  }, [page, pageSize])

  useEffect(() => {
    void load()
  }, [load])

  return (
    <Space direction="vertical" style={{ width: '100%' }} size="middle">
      <Button type="primary" onClick={() => setModal(true)}>
        Tạo tuyến
      </Button>
      <Table<RouteRow>
        rowKey="id"
        dataSource={items}
        pagination={{
          current: page,
          pageSize,
          total,
          showSizeChanger: true,
          onChange: (p, ps) => {
            setPage(p)
            setPageSize(ps)
          },
        }}
        columns={[
          { title: 'Tên', dataIndex: 'name' },
          { title: 'Loại', dataIndex: 'routeType', width: 120 },
          { title: 'Km', dataIndex: 'distanceKm', width: 100 },
          { title: 'Tạo lúc', dataIndex: 'createdAt', width: 200 },
          { title: 'Id', dataIndex: 'id', ellipsis: true },
        ]}
      />

      <Modal title="Tạo tuyến" open={modal} onCancel={() => setModal(false)} footer={null} destroyOnHidden>
        <Form
          layout="vertical"
          initialValues={{ routeType: 0, distanceKm: 0 }}
          onFinish={async (v: { name: string; routeType: api.RouteTypeEnum; distanceKm: number }) => {
            try {
              await api.createRoute(v)
              message.success('Đã tạo tuyến')
              setModal(false)
              await load()
            } catch (e) {
              message.error(apiErrorMessage(e))
            }
          }}
        >
          <Form.Item name="name" label="Tên tuyến" rules={[{ required: true }]}>
            <Input />
          </Form.Item>
          <Form.Item name="routeType" label="Loại" rules={[{ required: true }]}>
            <Select options={routeTypeOptions} />
          </Form.Item>
          <Form.Item name="distanceKm" label="Khoảng cách (km)" rules={[{ required: true }]}>
            <InputNumber min={0} step={0.1} style={{ width: '100%' }} />
          </Form.Item>
          <Button type="primary" htmlType="submit">
            Lưu
          </Button>
        </Form>
      </Modal>
    </Space>
  )
}
