import { BellOutlined } from '@ant-design/icons'
import { Badge, Button, Dropdown, Empty, List, Spin, Typography } from 'antd'
import { useCallback, useEffect, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import * as api from '../api/notificationApi'
import type { InAppNotificationDto } from '../api/notificationApi'

const POLL_MS = 60_000

export function NotificationBell() {
  const navigate = useNavigate()
  const [unreadCount, setUnreadCount] = useState(0)
  const [items, setItems] = useState<InAppNotificationDto[]>([])
  const [loading, setLoading] = useState(false)
  const [open, setOpen] = useState(false)

  const refreshCount = useCallback(async () => {
    try {
      setUnreadCount(await api.getMyUnreadCount())
    } catch {
      setUnreadCount(0)
    }
  }, [])

  const loadRecent = useCallback(async () => {
    setLoading(true)
    try {
      const page = await api.getMyNotifications({ page: 1, pageSize: 8 })
      setItems(page.items)
      setUnreadCount(page.unreadCount)
    } catch {
      setItems([])
    } finally {
      setLoading(false)
    }
  }, [])

  useEffect(() => {
    void refreshCount()
    const timer = window.setInterval(() => void refreshCount(), POLL_MS)
    return () => window.clearInterval(timer)
  }, [refreshCount])

  const onOpenChange = (next: boolean) => {
    setOpen(next)
    if (next) void loadRecent()
  }

  const markRead = async (id: string) => {
    await api.markNotificationRead(id)
    await loadRecent()
  }

  const dropdownContent = (
    <div style={{ width: 360, maxHeight: 420, overflow: 'auto', padding: 8 }}>
      <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: 8 }}>
        <Typography.Text strong>Thông báo</Typography.Text>
        <Button type="link" size="small" onClick={() => navigate('/notifications')}>
          Xem tất cả
        </Button>
      </div>
      {loading ? (
        <div style={{ textAlign: 'center', padding: 24 }}>
          <Spin />
        </div>
      ) : items.length === 0 ? (
        <Empty image={Empty.PRESENTED_IMAGE_SIMPLE} description="Không có thông báo" />
      ) : (
        <List
          size="small"
          dataSource={items}
          renderItem={(item) => (
            <List.Item
              style={{
                cursor: 'pointer',
                background: item.isRead ? undefined : 'rgba(22, 119, 255, 0.06)',
                borderRadius: 6,
                paddingInline: 8,
              }}
              onClick={() => {
                if (!item.isRead) void markRead(item.id)
              }}
            >
              <List.Item.Meta
                title={
                  <Typography.Text strong={!item.isRead} ellipsis>
                    {item.title}
                  </Typography.Text>
                }
                description={
                  <>
                    <Typography.Paragraph
                      type="secondary"
                      ellipsis={{ rows: 2 }}
                      style={{ marginBottom: 4 }}
                    >
                      {item.body}
                    </Typography.Paragraph>
                    <Typography.Text type="secondary" style={{ fontSize: 11 }}>
                      {new Date(item.createdAt).toLocaleString('vi-VN')}
                    </Typography.Text>
                  </>
                }
              />
            </List.Item>
          )}
        />
      )}
    </div>
  )

  return (
    <Dropdown
      open={open}
      onOpenChange={onOpenChange}
      trigger={['click']}
      popupRender={() => dropdownContent}
      placement="bottomRight"
    >
      <Badge count={unreadCount} size="small" offset={[-2, 2]}>
        <Button type="text" icon={<BellOutlined style={{ fontSize: 18 }} />} aria-label="Thông báo" />
      </Badge>
    </Dropdown>
  )
}
