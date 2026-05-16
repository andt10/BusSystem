import { App, Button, DatePicker, Form, Input, InputNumber, Modal, Select, Space, Table } from 'antd'
import dayjs from 'dayjs'
import { useCallback, useEffect, useState } from 'react'
import * as api from '../api/fleetApi'
import type { MaintenanceRecordDto, MaintenanceType } from '../api/fleetApi'
import { apiErrorMessage } from '../../../../shared/api/http'

type Props = {
  vehicleId: string
  onChanged?: () => void
}

export function MaintenanceTab({ vehicleId, onChanged }: Props) {
  const { message, modal } = App.useApp()
  const [records, setRecords] = useState<MaintenanceRecordDto[]>([])
  const [modalOpen, setModalOpen] = useState(false)
  const [editRecord, setEditRecord] = useState<MaintenanceRecordDto | null>(null)

  const load = useCallback(async () => {
    setRecords(await api.listMaintenance(vehicleId))
  }, [vehicleId])

  useEffect(() => {
    void load()
  }, [load])

  const typeOptions = Object.entries(api.maintenanceTypeLabels).map(([value, label]) => ({
    value: Number(value) as MaintenanceType,
    label,
  }))

  return (
    <Space direction="vertical" style={{ width: '100%' }} size="middle">
      <Button type="primary" onClick={() => setModalOpen(true)}>
        Thêm bảo dưỡng
      </Button>
      <Table
        rowKey="id"
        dataSource={records}
        columns={[
          { title: 'Ngày', dataIndex: 'serviceDate' },
          {
            title: 'Loại',
            dataIndex: 'type',
            render: (t: MaintenanceType) => api.maintenanceTypeLabels[t] ?? t,
          },
          {
            title: 'Chi phí (VND)',
            dataIndex: 'costVnd',
            render: (v: number) => v.toLocaleString('vi-VN'),
          },
          { title: 'Ghi chú', dataIndex: 'notes', ellipsis: true },
          {
            title: 'Thao tác',
            key: 'actions',
            width: 160,
            render: (_, record) => (
              <Space>
                <Button size="small" onClick={() => setEditRecord(record)}>
                  Sửa
                </Button>
                <Button
                  size="small"
                  danger
                  onClick={() =>
                    modal.confirm({
                      title: 'Xóa bản ghi bảo dưỡng?',
                      onOk: async () => {
                        await api.deleteMaintenance(vehicleId, record.id)
                        message.success('Đã xóa')
                        await load()
                        onChanged?.()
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

      <Modal
        title="Thêm bảo dưỡng"
        open={modalOpen}
        onCancel={() => setModalOpen(false)}
        footer={null}
        destroyOnHidden
      >
        <Form
          layout="vertical"
          initialValues={{ type: 0, costVnd: 0, serviceDate: dayjs() }}
          onFinish={async (v) => {
            try {
              await api.createMaintenance(vehicleId, {
                serviceDate: (v.serviceDate as dayjs.Dayjs).format('YYYY-MM-DD'),
                type: v.type,
                costVnd: v.costVnd,
                notes: v.notes,
              })
              message.success('Đã thêm')
              setModalOpen(false)
              await load()
              onChanged?.()
            } catch (e) {
              message.error(apiErrorMessage(e))
            }
          }}
        >
          <Form.Item name="serviceDate" label="Ngày" rules={[{ required: true }]}>
            <DatePicker style={{ width: '100%' }} format="YYYY-MM-DD" />
          </Form.Item>
          <Form.Item name="type" label="Loại bảo dưỡng" rules={[{ required: true }]}>
            <Select options={typeOptions} />
          </Form.Item>
          <Form.Item name="costVnd" label="Chi phí (VND)" rules={[{ required: true }]}>
            <InputNumber min={0} style={{ width: '100%' }} />
          </Form.Item>
          <Form.Item name="notes" label="Ghi chú">
            <Input.TextArea rows={3} />
          </Form.Item>
          <Button type="primary" htmlType="submit">
            Lưu
          </Button>
        </Form>
      </Modal>

      <Modal
        title="Sửa bảo dưỡng"
        open={editRecord !== null}
        onCancel={() => setEditRecord(null)}
        footer={null}
        destroyOnHidden
      >
        {editRecord && (
          <Form
            layout="vertical"
            initialValues={{
              serviceDate: dayjs(editRecord.serviceDate),
              type: editRecord.type,
              costVnd: editRecord.costVnd,
              notes: editRecord.notes,
            }}
            onFinish={async (v) => {
              try {
                await api.updateMaintenance(vehicleId, editRecord.id, {
                  serviceDate: (v.serviceDate as dayjs.Dayjs).format('YYYY-MM-DD'),
                  type: v.type,
                  costVnd: v.costVnd,
                  notes: v.notes,
                })
                message.success('Đã cập nhật')
                setEditRecord(null)
                await load()
                onChanged?.()
              } catch (e) {
                message.error(apiErrorMessage(e))
              }
            }}
          >
            <Form.Item name="serviceDate" label="Ngày" rules={[{ required: true }]}>
              <DatePicker style={{ width: '100%' }} format="YYYY-MM-DD" />
            </Form.Item>
            <Form.Item name="type" label="Loại bảo dưỡng" rules={[{ required: true }]}>
              <Select options={typeOptions} />
            </Form.Item>
            <Form.Item name="costVnd" label="Chi phí (VND)" rules={[{ required: true }]}>
              <InputNumber min={0} style={{ width: '100%' }} />
            </Form.Item>
            <Form.Item name="notes" label="Ghi chú">
              <Input.TextArea rows={3} />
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
