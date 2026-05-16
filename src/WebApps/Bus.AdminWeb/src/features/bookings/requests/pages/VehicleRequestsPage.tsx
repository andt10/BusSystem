import {
  App,
  Button,
  Card,
  DatePicker,
  Drawer,
  Form,
  Input,
  InputNumber,
  Modal,
  Select,
  Space,
  Table,
  Tag,
  Typography,
} from 'antd'
import dayjs, { type Dayjs } from 'dayjs'
import { useCallback, useEffect, useState } from 'react'
import { useAuth } from '../../../auth/hooks/AuthContext'
import { apiErrorMessage } from '../../../../shared/api/http'
import * as api from '../api/vehicleRequestApi'
import type { VehicleRequestDto, VehicleRequestStatus } from '../api/vehicleRequestApi'
import { VehicleRequestStatusTimeline } from '../components/VehicleRequestStatusTimeline'

const vehicleTypeOptions = [
  { value: 0, label: 'StandardBus' },
  { value: 1, label: 'MiniBus' },
  { value: 2, label: 'Van' },
]

const statusOptions: { value: VehicleRequestStatus; label: string }[] = [
  { value: 'Pending', label: 'Chờ duyệt' },
  { value: 'ApprovedByManager', label: 'Đã duyệt QL' },
  { value: 'AssignedVehicle', label: 'Đã phân xe' },
  { value: 'Completed', label: 'Hoàn thành' },
  { value: 'Rejected', label: 'Từ chối' },
]

function statusColor(status: VehicleRequestStatus) {
  switch (status) {
    case 'Pending':
      return 'gold'
    case 'ApprovedByManager':
      return 'blue'
    case 'AssignedVehicle':
      return 'cyan'
    case 'Completed':
      return 'green'
    case 'Rejected':
      return 'red'
    default:
      return 'default'
  }
}

const DEMO_VEHICLE_ID = '22222222-2222-2222-2222-222222222222'

export function VehicleRequestsPage() {
  const { message } = App.useApp()
  const { user } = useAuth()
  const isAdmin = user?.roles.includes('Admin') ?? false

  const [items, setItems] = useState<VehicleRequestDto[]>([])
  const [total, setTotal] = useState(0)
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(20)
  const [statusFilter, setStatusFilter] = useState<VehicleRequestStatus | undefined>()
  const [loading, setLoading] = useState(false)
  const [detail, setDetail] = useState<VehicleRequestDto | null>(null)
  const [createOpen, setCreateOpen] = useState(false)
  const [assignOpen, setAssignOpen] = useState(false)
  const [rejectOpen, setRejectOpen] = useState(false)
  const [form] = Form.useForm()
  const [assignForm] = Form.useForm()
  const [rejectForm] = Form.useForm()

  const load = useCallback(async () => {
    setLoading(true)
    try {
      const res = await api.listVehicleRequests({ status: statusFilter, page, pageSize })
      setItems(res.items)
      setTotal(res.totalCount)
    } catch (err) {
      message.error(apiErrorMessage(err))
    } finally {
      setLoading(false)
    }
  }, [message, page, pageSize, statusFilter])

  useEffect(() => {
    void load()
  }, [load])

  const openDetail = async (id: string) => {
    try {
      setDetail(await api.getVehicleRequest(id))
    } catch (err) {
      message.error(apiErrorMessage(err))
    }
  }

  return (
    <Space direction="vertical" style={{ width: '100%' }} size="large">
      <Typography.Title level={4} style={{ margin: 0 }}>
        Yêu cầu xe
      </Typography.Title>

      <Card>
        <Space wrap style={{ marginBottom: 16 }}>
          <Select
            allowClear
            placeholder="Lọc trạng thái"
            style={{ width: 200 }}
            options={statusOptions}
            value={statusFilter}
            onChange={(v) => {
              setStatusFilter(v)
              setPage(1)
            }}
          />
          <Button type="primary" onClick={() => setCreateOpen(true)}>
            Tạo yêu cầu
          </Button>
          <Button onClick={() => void load()}>Tải lại</Button>
        </Space>

        <Table
          rowKey="id"
          loading={loading}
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
            {
              title: 'Ngày cần',
              dataIndex: 'dateNeeded',
              render: (d: string) => dayjs(d).format('DD/MM/YYYY'),
            },
            {
              title: 'Loại xe',
              dataIndex: 'vehicleType',
              render: (v: number) => vehicleTypeOptions.find((o) => o.value === v)?.label ?? v,
            },
            { title: 'SL', dataIndex: 'quantity', width: 60 },
            {
              title: 'Mục đích',
              dataIndex: 'purpose',
              ellipsis: true,
            },
            {
              title: 'Trạng thái',
              dataIndex: 'status',
              render: (s: VehicleRequestStatus) => (
                <Tag color={statusColor(s)}>{statusOptions.find((o) => o.value === s)?.label ?? s}</Tag>
              ),
            },
            {
              title: '',
              width: 120,
              render: (_, row) => (
                <Button size="small" onClick={() => void openDetail(row.id)}>
                  Chi tiết
                </Button>
              ),
            },
          ]}
        />
      </Card>

      <Modal
        title="Tạo yêu cầu xe"
        open={createOpen}
        onCancel={() => {
          setCreateOpen(false)
          form.resetFields()
        }}
        footer={null}
        destroyOnClose
      >
        <Form
          form={form}
          layout="vertical"
          initialValues={{ quantity: 1, vehicleType: 0 }}
          onFinish={async (v: {
            vehicleType: api.VehicleTypeEnum
            quantity: number
            dateNeeded: Dayjs
            purpose: string
          }) => {
            try {
              await api.createVehicleRequest({
                vehicleType: v.vehicleType,
                quantity: v.quantity,
                dateNeeded: v.dateNeeded.format('YYYY-MM-DD'),
                purpose: v.purpose,
              })
              message.success('Đã tạo yêu cầu')
              setCreateOpen(false)
              form.resetFields()
              await load()
            } catch (err) {
              message.error(apiErrorMessage(err))
            }
          }}
        >
          <Form.Item name="vehicleType" label="Loại xe" rules={[{ required: true }]}>
            <Select options={vehicleTypeOptions} />
          </Form.Item>
          <Form.Item name="quantity" label="Số lượng" rules={[{ required: true }]}>
            <InputNumber min={1} max={50} style={{ width: '100%' }} />
          </Form.Item>
          <Form.Item name="dateNeeded" label="Ngày cần xe" rules={[{ required: true }]}>
            <DatePicker style={{ width: '100%' }} disabledDate={(d) => d.isBefore(dayjs(), 'day')} />
          </Form.Item>
          <Form.Item name="purpose" label="Mục đích" rules={[{ required: true, max: 500 }]}>
            <Input.TextArea rows={3} />
          </Form.Item>
          <Button type="primary" htmlType="submit" block>
            Gửi yêu cầu
          </Button>
        </Form>
      </Modal>

      <Drawer
        title="Chi tiết yêu cầu xe"
        width={480}
        open={!!detail}
        onClose={() => setDetail(null)}
        extra={
          detail && isAdmin ? (
            <Space wrap>
              {detail.status === 'Pending' && (
                <>
                  <Button
                    type="primary"
                    onClick={async () => {
                      await api.approveVehicleRequest(detail.id)
                      message.success('Đã duyệt')
                      const updated = await api.getVehicleRequest(detail.id)
                      setDetail(updated)
                      await load()
                    }}
                  >
                    Duyệt
                  </Button>
                  <Button danger onClick={() => setRejectOpen(true)}>
                    Từ chối
                  </Button>
                </>
              )}
              {detail.status === 'ApprovedByManager' && (
                <Button type="primary" onClick={() => setAssignOpen(true)}>
                  Phân xe
                </Button>
              )}
              {detail.status === 'AssignedVehicle' && (
                <Button
                  onClick={async () => {
                    await api.completeVehicleRequest(detail.id)
                    message.success('Đã hoàn thành')
                    const updated = await api.getVehicleRequest(detail.id)
                    setDetail(updated)
                    await load()
                  }}
                >
                  Hoàn thành
                </Button>
              )}
            </Space>
          ) : null
        }
      >
        {detail && (
          <Space direction="vertical" style={{ width: '100%' }} size="middle">
            <Typography.Paragraph>
              <strong>Mục đích:</strong> {detail.purpose}
            </Typography.Paragraph>
            <Typography.Text type="secondary">
              Ngày cần: {dayjs(detail.dateNeeded).format('DD/MM/YYYY')} · SL: {detail.quantity}
            </Typography.Text>
            {detail.rejectionReason && (
              <Typography.Text type="danger">Lý do từ chối: {detail.rejectionReason}</Typography.Text>
            )}
            {detail.assignedVehicleId && (
              <Typography.Text>
                Xe phân công: <Typography.Text code>{detail.assignedVehicleId}</Typography.Text>
              </Typography.Text>
            )}
            <Card size="small" title="Tiến trình">
              <VehicleRequestStatusTimeline timeline={detail.timeline} />
            </Card>
          </Space>
        )}
      </Drawer>

      <Modal
        title="Phân xe"
        open={assignOpen}
        onCancel={() => {
          setAssignOpen(false)
          assignForm.resetFields()
        }}
        onOk={() => assignForm.submit()}
        destroyOnClose
      >
        <Typography.Paragraph type="secondary">
          Nhập ID xe (demo): <Typography.Text code>{DEMO_VEHICLE_ID}</Typography.Text>
        </Typography.Paragraph>
        <Form
          form={assignForm}
          layout="vertical"
          initialValues={{ vehicleId: DEMO_VEHICLE_ID }}
          onFinish={async (v: { vehicleId: string }) => {
            if (!detail) return
            try {
              await api.assignVehicleToRequest(detail.id, v.vehicleId)
              message.success('Đã phân xe')
              setAssignOpen(false)
              const updated = await api.getVehicleRequest(detail.id)
              setDetail(updated)
              await load()
            } catch (err) {
              message.error(apiErrorMessage(err))
            }
          }}
        >
          <Form.Item name="vehicleId" label="Vehicle ID" rules={[{ required: true }]}>
            <Input />
          </Form.Item>
        </Form>
      </Modal>

      <Modal
        title="Từ chối yêu cầu"
        open={rejectOpen}
        onCancel={() => {
          setRejectOpen(false)
          rejectForm.resetFields()
        }}
        onOk={() => rejectForm.submit()}
        destroyOnClose
      >
        <Form
          form={rejectForm}
          layout="vertical"
          onFinish={async (v: { reason?: string }) => {
            if (!detail) return
            try {
              await api.rejectVehicleRequest(detail.id, v.reason)
              message.success('Đã từ chối')
              setRejectOpen(false)
              const updated = await api.getVehicleRequest(detail.id)
              setDetail(updated)
              await load()
            } catch (err) {
              message.error(apiErrorMessage(err))
            }
          }}
        >
          <Form.Item name="reason" label="Lý do (tuỳ chọn)">
            <Input.TextArea rows={3} maxLength={500} />
          </Form.Item>
        </Form>
      </Modal>
    </Space>
  )
}
