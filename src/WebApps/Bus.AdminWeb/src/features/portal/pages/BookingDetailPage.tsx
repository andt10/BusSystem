import { App, Button, Card, Descriptions, Input, Modal, Rate, Space, Tag, Typography } from 'antd'
import { useCallback, useEffect, useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import * as bookingApi from '../api/bookingApi'
import type { BookingListItem } from '../api/bookingApi'
import { bookingStatusMeta, vehicleTypeLabel } from '../utils/labels'
import { apiErrorMessage } from '../../../shared/api/http'

export function BookingDetailPage() {
  const { id } = useParams<{ id: string }>()
  const navigate = useNavigate()
  const { message, modal } = App.useApp()
  const [booking, setBooking] = useState<BookingListItem | null>(null)
  const [loading, setLoading] = useState(true)
  const [ratingOpen, setRatingOpen] = useState(false)
  const [stars, setStars] = useState(5)
  const [comment, setComment] = useState('')
  const [submitting, setSubmitting] = useState(false)

  const load = useCallback(async () => {
    if (!id) return
    setLoading(true)
    try {
      setBooking(await bookingApi.getBooking(id))
    } catch (e) {
      message.error(apiErrorMessage(e, 'Không tải được booking'))
    } finally {
      setLoading(false)
    }
  }, [id, message])

  useEffect(() => {
    void load()
  }, [load])

  const canCancel =
    booking && (booking.status === 'Pending' || booking.status === 'Confirmed')

  const canRate = booking?.status === 'Completed' && booking.ratingStars == null

  const onCancel = () => {
    if (!booking) return
    modal.confirm({
      title: 'Hủy booking?',
      content: 'Bạn chắc chắn muốn hủy yêu cầu này?',
      okText: 'Hủy booking',
      okButtonProps: { danger: true },
      cancelText: 'Đóng',
      onOk: async () => {
        try {
          await bookingApi.cancelBooking(booking.id)
          message.success('Đã hủy booking')
          await load()
        } catch (e) {
          message.error(apiErrorMessage(e))
        }
      },
    })
  }

  const onRate = async () => {
    if (!booking) return
    setSubmitting(true)
    try {
      await bookingApi.rateBooking(booking.id, stars, comment)
      message.success('Cảm ơn bạn đã đánh giá')
      setRatingOpen(false)
      await load()
    } catch (e) {
      message.error(apiErrorMessage(e))
    } finally {
      setSubmitting(false)
    }
  }

  if (!id) {
    return <Typography.Text>Không tìm thấy booking.</Typography.Text>
  }

  if (!loading && !booking) {
    return (
      <Space direction="vertical">
        <Typography.Text>Không tìm thấy booking.</Typography.Text>
        <Link to="/portal/my-bookings">Quay lại danh sách</Link>
      </Space>
    )
  }

  const status = booking ? bookingStatusMeta(booking.status) : null

  return (
    <Space direction="vertical" size="large" style={{ width: '100%' }}>
      <Button type="link" style={{ padding: 0 }} onClick={() => navigate('/portal/my-bookings')}>
        ← Booking của tôi
      </Button>
      <Card loading={loading} title="Chi tiết booking">
        {booking && status && (
          <>
            <Space style={{ marginBottom: 16 }}>
              <Tag color={status.color}>{status.label}</Tag>
              {booking.ratingStars != null && (
                <span>
                  Đánh giá: <Rate disabled value={booking.ratingStars} />
                </span>
              )}
            </Space>
            <Descriptions bordered column={1} size="small">
              <Descriptions.Item label="Mã booking">{booking.id}</Descriptions.Item>
              <Descriptions.Item label="Ngày đi">{booking.travelDate}</Descriptions.Item>
              <Descriptions.Item label="Loại xe">
                {vehicleTypeLabel(booking.requestedVehicleType)}
              </Descriptions.Item>
              <Descriptions.Item label="Số người">{booking.passengerCount}</Descriptions.Item>
              <Descriptions.Item label="Giá (VNĐ)">
                {booking.priceVnd != null ? booking.priceVnd.toLocaleString('vi-VN') : 'Chưa có'}
              </Descriptions.Item>
              <Descriptions.Item label="Xe phân công">
                {booking.vehicleId ?? 'Chưa phân công'}
              </Descriptions.Item>
              <Descriptions.Item label="Tài xế">
                {booking.driverId ?? 'Chưa phân công'}
              </Descriptions.Item>
              <Descriptions.Item label="Hành khách">
                {booking.passengers.map((p) => (
                  <div key={p.id}>
                    {p.fullName}
                    {p.phone ? ` — ${p.phone}` : ''}
                  </div>
                ))}
              </Descriptions.Item>
              {booking.cancellationReason && (
                <Descriptions.Item label="Lý do hủy">{booking.cancellationReason}</Descriptions.Item>
              )}
              {booking.ratingComment && (
                <Descriptions.Item label="Nhận xét">{booking.ratingComment}</Descriptions.Item>
              )}
            </Descriptions>
            <Space style={{ marginTop: 24 }}>
              {canCancel && (
                <Button danger onClick={onCancel}>
                  Hủy booking
                </Button>
              )}
              {canRate && (
                <Button type="primary" onClick={() => setRatingOpen(true)}>
                  Đánh giá chuyến đi
                </Button>
              )}
            </Space>
          </>
        )}
      </Card>
      <Modal
        title="Đánh giá sau chuyến"
        open={ratingOpen}
        onCancel={() => setRatingOpen(false)}
        onOk={() => void onRate()}
        confirmLoading={submitting}
        okText="Gửi đánh giá"
      >
        <Space direction="vertical" style={{ width: '100%' }}>
          <Rate value={stars} onChange={setStars} />
          <Input.TextArea
            rows={3}
            placeholder="Ghi chú (tuỳ chọn)"
            value={comment}
            onChange={(e) => setComment(e.target.value)}
            maxLength={500}
          />
        </Space>
      </Modal>
    </Space>
  )
}
