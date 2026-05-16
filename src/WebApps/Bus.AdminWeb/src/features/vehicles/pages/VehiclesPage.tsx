import { App, Button, Form, Input, InputNumber, Modal, Space, Table, Tabs } from 'antd'
import { useCallback, useEffect, useState } from 'react'
import * as api from '../api/vehicleApi'
import type { SupplierDto } from '../api/vehicleApi'
import { apiErrorMessage } from '../../../shared/api/http'
import { FleetListPanel } from '../fleet/components/FleetListPanel'

export function VehiclesPage() {
  const { message, modal } = App.useApp()
  const [suppliers, setSuppliers] = useState<SupplierDto[]>([])
  const [createModal, setCreateModal] = useState(false)
  const [editSupplier, setEditSupplier] = useState<SupplierDto | null>(null)
  const [tierModal, setTierModal] = useState<string | null>(null)

  const load = useCallback(async () => {
    setSuppliers(await api.listSuppliers())
  }, [])

  useEffect(() => {
    void load()
  }, [load])

  return (
    <div>
    <Tabs
      items={[
        {
          key: 'fleet',
          label: 'Đội xe',
          children: <FleetListPanel />,
        },
        {
          key: 'suppliers',
          label: 'Nhà cung cấp',
          children: (
            <Space direction="vertical" style={{ width: '100%' }} size="middle">
              <Button type="primary" onClick={() => setCreateModal(true)}>
                Thêm NCC
              </Button>
              <Table
                rowKey="id"
                dataSource={suppliers}
                columns={[
                  { title: 'Tên', dataIndex: 'name' },
                  { title: 'Hợp đồng', dataIndex: 'contractNo' },
                  { title: 'Hệ số nhiên liệu', dataIndex: 'fuelAdjustmentCoefficient' },
                  {
                    title: 'Thao tác',
                    key: 'actions',
                    width: 220,
                    render: (_, record: SupplierDto) => (
                      <Space>
                        <Button size="small" onClick={() => setEditSupplier(record)}>
                          Sửa
                        </Button>
                        <Button size="small" onClick={() => setTierModal(record.id)}>
                          Thêm giá
                        </Button>
                        <Button
                          size="small"
                          danger
                          onClick={() =>
                            modal.confirm({
                              title: 'Xóa NCC?',
                              onOk: async () => {
                                await api.deleteSupplier(record.id)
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
                expandable={{
                  expandedRowRender: (record) => (
                    <Table
                      size="small"
                      rowKey="id"
                      pagination={false}
                      dataSource={record.tiers}
                      columns={[
                        { title: 'Loại xe', dataIndex: 'vehicleType' },
                        { title: 'Giá/km', dataIndex: 'ratePerKmVnd' },
                        { title: 'Từ', dataIndex: 'effectiveFrom' },
                        {
                          title: '',
                          render: (_, tier) => (
                            <Button
                              size="small"
                              danger
                              onClick={async () => {
                                await api.deleteTier(tier.id)
                                message.success('Đã xóa bảng giá')
                                await load()
                              }}
                            >
                              Xóa
                            </Button>
                          ),
                        },
                      ]}
                    />
                  ),
                }}
              />
            </Space>
          ),
        },
      ]}
    />

      <Modal title="Thêm NCC" open={createModal} onCancel={() => setCreateModal(false)} footer={null} destroyOnHidden>
        <Form
          layout="vertical"
          initialValues={{ fuelAdjustmentCoefficient: 1 }}
          onFinish={async (v) => {
            try {
              await api.createSupplier(v)
              message.success('Đã tạo')
              setCreateModal(false)
              await load()
            } catch (e) {
              message.error(apiErrorMessage(e))
            }
          }}
        >
          <Form.Item name="name" label="Tên" rules={[{ required: true }]}>
            <Input />
          </Form.Item>
          <Form.Item name="contractNo" label="Số HĐ">
            <Input />
          </Form.Item>
          <Form.Item name="fuelAdjustmentCoefficient" label="Hệ số nhiên liệu" rules={[{ required: true }]}>
            <InputNumber min={0.01} step={0.01} style={{ width: '100%' }} />
          </Form.Item>
          <Button type="primary" htmlType="submit">
            Lưu
          </Button>
        </Form>
      </Modal>

      <Modal title="Sửa NCC" open={editSupplier !== null} onCancel={() => setEditSupplier(null)} footer={null} destroyOnHidden>
        {editSupplier && (
          <Form
            layout="vertical"
            initialValues={editSupplier}
            onFinish={async (v) => {
              try {
                await api.updateSupplier(editSupplier.id, v)
                message.success('Đã cập nhật')
                setEditSupplier(null)
                await load()
              } catch (e) {
                message.error(apiErrorMessage(e))
              }
            }}
          >
            <Form.Item name="name" label="Tên" rules={[{ required: true }]}>
              <Input />
            </Form.Item>
            <Form.Item name="contractNo" label="Số HĐ">
              <Input />
            </Form.Item>
            <Form.Item name="fuelAdjustmentCoefficient" label="Hệ số nhiên liệu" rules={[{ required: true }]}>
              <InputNumber min={0.01} step={0.01} style={{ width: '100%' }} />
            </Form.Item>
            <Button type="primary" htmlType="submit">
              Lưu
            </Button>
          </Form>
        )}
      </Modal>

      <Modal title="Thêm bảng giá" open={tierModal !== null} onCancel={() => setTierModal(null)} footer={null} destroyOnHidden>
        {tierModal && (
          <Form
            layout="vertical"
            initialValues={{ vehicleType: 0, ratePerKmVnd: 10000, effectiveFrom: '2020-01-01' }}
            onFinish={async (v) => {
              try {
                await api.createTier(tierModal, v)
                message.success('Đã thêm bảng giá')
                setTierModal(null)
                await load()
              } catch (e) {
                message.error(apiErrorMessage(e))
              }
            }}
          >
            <Form.Item name="vehicleType" label="Loại xe" rules={[{ required: true }]}>
              <InputNumber min={0} max={2} style={{ width: '100%' }} />
            </Form.Item>
            <Form.Item name="ratePerKmVnd" label="Giá/km (VND)" rules={[{ required: true }]}>
              <InputNumber min={0} style={{ width: '100%' }} />
            </Form.Item>
            <Form.Item name="effectiveFrom" label="Hiệu lực từ (yyyy-MM-dd)" rules={[{ required: true }]}>
              <Input />
            </Form.Item>
            <Form.Item name="effectiveTo" label="Đến (để trống = vô thời hạn)">
              <Input />
            </Form.Item>
            <Button type="primary" htmlType="submit">
              Lưu
            </Button>
          </Form>
        )}
      </Modal>
    </div>
  )
}
