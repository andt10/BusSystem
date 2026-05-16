import { App, Button, Form, Input, Modal, Space, Switch, Table } from 'antd'
import { useCallback, useEffect, useState } from 'react'
import * as api from '../api/schedulingApi'
import type { TripScheduleDto } from '../api/schedulingApi'
import { apiErrorMessage } from '../../../shared/api/http'

export function SchedulingPage() {
  const { message, modal } = App.useApp()
  const [items, setItems] = useState<TripScheduleDto[]>([])
  const [createModal, setCreateModal] = useState(false)
  const [editRow, setEditRow] = useState<TripScheduleDto | null>(null)

  const load = useCallback(async () => {
    setItems(await api.listTripSchedules())
  }, [])

  useEffect(() => {
    void load()
  }, [load])

  return (
    <Space direction="vertical" style={{ width: '100%' }} size="middle">
      <Button type="primary" onClick={() => setCreateModal(true)}>
        Thêm lịch chuyến
      </Button>
      <Table
        rowKey="id"
        dataSource={items}
        columns={[
          { title: 'RouteId', dataIndex: 'routeId', ellipsis: true },
          { title: 'Thời gian', dataIndex: 'scheduledAt', width: 200 },
          { title: 'Ghi chú', dataIndex: 'notes' },
          { title: 'Active', dataIndex: 'isActive', width: 80, render: (v: boolean) => (v ? 'Có' : 'Không') },
          {
            title: 'Thao tác',
            width: 160,
            render: (_, record) => (
              <Space>
                <Button size="small" onClick={() => setEditRow(record)}>
                  Sửa
                </Button>
                <Button
                  size="small"
                  danger
                  onClick={() =>
                    modal.confirm({
                      title: 'Xóa lịch?',
                      onOk: async () => {
                        await api.deleteTripSchedule(record.id)
                        message.success('Đã xóa')
                        await load()
                      },
                    })
                  }
                >
                  Xóa
                </Button>
              </Space>
            ),
          },
        ]}
      />

      <Modal title="Thêm lịch" open={createModal} onCancel={() => setCreateModal(false)} footer={null} destroyOnHidden>
        <Form
          layout="vertical"
          initialValues={{ isActive: true }}
          onFinish={async (v) => {
            try {
              await api.createTripSchedule(v)
              message.success('Đã tạo')
              setCreateModal(false)
              await load()
            } catch (e) {
              message.error(apiErrorMessage(e))
            }
          }}
        >
          <Form.Item name="routeId" label="RouteId (Guid)" rules={[{ required: true }]}>
            <Input />
          </Form.Item>
          <Form.Item name="scheduledAt" label="Thời gian (ISO)" rules={[{ required: true }]}>
            <Input placeholder="2026-05-16T08:00:00Z" />
          </Form.Item>
          <Form.Item name="notes" label="Ghi chú">
            <Input />
          </Form.Item>
          <Form.Item name="isActive" label="Kích hoạt" valuePropName="checked">
            <Switch />
          </Form.Item>
          <Button type="primary" htmlType="submit">
            Lưu
          </Button>
        </Form>
      </Modal>

      <Modal title="Sửa lịch" open={editRow !== null} onCancel={() => setEditRow(null)} footer={null} destroyOnHidden>
        {editRow && (
          <Form
            layout="vertical"
            initialValues={editRow}
            onFinish={async (v) => {
              try {
                await api.updateTripSchedule(editRow.id, v)
                message.success('Đã cập nhật')
                setEditRow(null)
                await load()
              } catch (e) {
                message.error(apiErrorMessage(e))
              }
            }}
          >
            <Form.Item name="routeId" label="RouteId" rules={[{ required: true }]}>
              <Input />
            </Form.Item>
            <Form.Item name="scheduledAt" label="Thời gian (ISO)" rules={[{ required: true }]}>
              <Input />
            </Form.Item>
            <Form.Item name="notes" label="Ghi chú">
              <Input />
            </Form.Item>
            <Form.Item name="isActive" label="Kích hoạt" valuePropName="checked">
              <Switch />
            </Form.Item>
            <Button type="primary" htmlType="submit">
              Lưu
            </Button>
          </Form>
        )}
      </Modal>
    </Space>
  )
}
