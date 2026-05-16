import { App, Button, Form, Input, Modal, Space, Table, Tabs, Tag, Typography } from 'antd'
import { useCallback, useEffect, useState } from 'react'
import * as api from '../api/notificationApi'
import type { InAppNotificationDto, NotificationLogDto } from '../api/notificationApi'
import { apiErrorMessage } from '../../../shared/api/http'

export function NotificationsPage() {
  const { message, modal } = App.useApp()
  const [activeTab, setActiveTab] = useState('in-app')

  return (
    <Space direction="vertical" style={{ width: '100%' }} size="middle">
      <Typography.Title level={4} style={{ margin: 0 }}>
        Thông báo
      </Typography.Title>
      <Tabs
        activeKey={activeTab}
        onChange={setActiveTab}
        items={[
          { key: 'in-app', label: 'Trong ứng dụng', children: <InAppNotificationsTab /> },
          { key: 'email-logs', label: 'Lịch sử email', children: <EmailLogsTab message={message} modal={modal} /> },
        ]}
      />
    </Space>
  )
}

function InAppNotificationsTab() {
  const { message } = App.useApp()
  const [items, setItems] = useState<InAppNotificationDto[]>([])
  const [total, setTotal] = useState(0)
  const [page, setPage] = useState(1)
  const [unreadOnly, setUnreadOnly] = useState(false)
  const [loading, setLoading] = useState(false)
  const pageSize = 15

  const load = useCallback(async () => {
    setLoading(true)
    try {
      const data = await api.getMyNotifications({ unreadOnly, page, pageSize })
      setItems(data.items)
      setTotal(data.total)
    } catch (e) {
      message.error(apiErrorMessage(e))
    } finally {
      setLoading(false)
    }
  }, [message, unreadOnly, page])

  useEffect(() => {
    void load()
  }, [load])

  return (
    <Space direction="vertical" style={{ width: '100%' }} size="middle">
      <Space>
        <Button type={unreadOnly ? 'default' : 'primary'} onClick={() => { setUnreadOnly(false); setPage(1) }}>
          Tất cả
        </Button>
        <Button type={unreadOnly ? 'primary' : 'default'} onClick={() => { setUnreadOnly(true); setPage(1) }}>
          Chưa đọc
        </Button>
      </Space>
      <Table
        rowKey="id"
        loading={loading}
        dataSource={items}
        pagination={{
          current: page,
          pageSize,
          total,
          onChange: (p) => setPage(p),
          showSizeChanger: false,
        }}
        columns={[
          {
            title: 'Loại',
            dataIndex: 'category',
            width: 120,
            render: (c: string) => (
              <Tag color={c === 'Maintenance' ? 'orange' : c === 'Booking' ? 'blue' : 'default'}>{c}</Tag>
            ),
          },
          { title: 'Tiêu đề', dataIndex: 'title' },
          { title: 'Nội dung', dataIndex: 'body', ellipsis: true },
          {
            title: 'Trạng thái',
            width: 100,
            render: (_, r) => (r.isRead ? <Tag>Đã đọc</Tag> : <Tag color="processing">Mới</Tag>),
          },
          {
            title: 'Thời gian',
            dataIndex: 'createdAt',
            width: 180,
            render: (v: string) => new Date(v).toLocaleString('vi-VN'),
          },
          {
            title: '',
            width: 120,
            render: (_, r) =>
              !r.isRead ? (
                <Button
                  size="small"
                  onClick={async () => {
                    await api.markNotificationRead(r.id)
                    message.success('Đã đánh dấu đọc')
                    await load()
                  }}
                >
                  Đánh dấu đọc
                </Button>
              ) : null,
          },
        ]}
      />
    </Space>
  )
}

function EmailLogsTab({
  message,
  modal,
}: {
  message: ReturnType<typeof App.useApp>['message']
  modal: ReturnType<typeof App.useApp>['modal']
}) {
  const [items, setItems] = useState<NotificationLogDto[]>([])
  const [createModal, setCreateModal] = useState(false)
  const [editRow, setEditRow] = useState<NotificationLogDto | null>(null)

  const load = useCallback(async () => {
    setItems(await api.listNotificationLogs())
  }, [])

  useEffect(() => {
    void load()
  }, [load])

  return (
    <Space direction="vertical" style={{ width: '100%' }} size="middle">
      <Button type="primary" onClick={() => setCreateModal(true)}>
        Thêm log
      </Button>
      <Table
        rowKey="id"
        dataSource={items}
        columns={[
          { title: 'Loại', dataIndex: 'type', width: 120 },
          { title: 'Người nhận', dataIndex: 'recipient' },
          { title: 'Tiêu đề', dataIndex: 'subject' },
          { title: 'Trạng thái', dataIndex: 'status', width: 100 },
          { title: 'Gửi lúc', dataIndex: 'sentAt', width: 200 },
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
                      title: 'Xóa log?',
                      onOk: async () => {
                        await api.deleteNotificationLog(record.id)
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

      <Modal title="Thêm log" open={createModal} onCancel={() => setCreateModal(false)} footer={null} destroyOnHidden>
        <Form
          layout="vertical"
          initialValues={{ status: 'Sent' }}
          onFinish={async (v) => {
            try {
              await api.createNotificationLog(v)
              message.success('Đã tạo')
              setCreateModal(false)
              await load()
            } catch (e) {
              message.error(apiErrorMessage(e))
            }
          }}
        >
          <Form.Item name="type" label="Loại" rules={[{ required: true }]}>
            <Input />
          </Form.Item>
          <Form.Item name="recipient" label="Người nhận" rules={[{ required: true }]}>
            <Input />
          </Form.Item>
          <Form.Item name="subject" label="Tiêu đề" rules={[{ required: true }]}>
            <Input />
          </Form.Item>
          <Form.Item name="status" label="Trạng thái" rules={[{ required: true }]}>
            <Input />
          </Form.Item>
          <Button type="primary" htmlType="submit">
            Lưu
          </Button>
        </Form>
      </Modal>

      <Modal title="Sửa log" open={editRow !== null} onCancel={() => setEditRow(null)} footer={null} destroyOnHidden>
        {editRow && (
          <Form
            layout="vertical"
            initialValues={editRow}
            onFinish={async (v) => {
              try {
                await api.updateNotificationLog(editRow.id, v)
                message.success('Đã cập nhật')
                setEditRow(null)
                await load()
              } catch (e) {
                message.error(apiErrorMessage(e))
              }
            }}
          >
            <Form.Item name="type" label="Loại" rules={[{ required: true }]}>
              <Input />
            </Form.Item>
            <Form.Item name="recipient" label="Người nhận" rules={[{ required: true }]}>
              <Input />
            </Form.Item>
            <Form.Item name="subject" label="Tiêu đề" rules={[{ required: true }]}>
              <Input />
            </Form.Item>
            <Form.Item name="status" label="Trạng thái" rules={[{ required: true }]}>
              <Input />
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
