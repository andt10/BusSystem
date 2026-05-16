import { App, Button, Form, Input, InputNumber, Modal, Select, Space, Table, Upload } from 'antd'
import { UploadOutlined } from '@ant-design/icons'
import { useCallback, useEffect, useMemo, useState } from 'react'
import * as fleetApi from '../../api/fleetApi'
import * as supplierApi from '../../api/vehicleApi'
import type { VehicleDto, VehicleFeatureDto, VehicleCategoryDto, VehicleStatus } from '../../api/fleetApi'
import type { SupplierDto } from '../../api/vehicleApi'
import { VehicleStatusBadge } from '../components/VehicleStatusBadge'
import { apiErrorMessage } from '../../../../shared/api/http'

export function VehicleFleetPage() {
  const { message, modal } = App.useApp()
  const [vehicles, setVehicles] = useState<VehicleDto[]>([])
  const [categories, setCategories] = useState<VehicleCategoryDto[]>([])
  const [suppliers, setSuppliers] = useState<SupplierDto[]>([])
  const [features, setFeatures] = useState<VehicleFeatureDto[]>([])
  const [categoryFilter, setCategoryFilter] = useState<string>()
  const [supplierFilter, setSupplierFilter] = useState<string>()
  const [statusFilter, setStatusFilter] = useState<VehicleStatus>()
  const [modalOpen, setModalOpen] = useState(false)
  const [editing, setEditing] = useState<VehicleDto | null>(null)

  const loadMeta = useCallback(async () => {
    const [cats, sups, feats] = await Promise.all([
      fleetApi.listCategories(),
      supplierApi.listSuppliers(),
      fleetApi.listFeatures(),
    ])
    setCategories(cats)
    setSuppliers(sups)
    setFeatures(feats)
  }, [])

  const loadFleet = useCallback(async () => {
    setVehicles(
      await fleetApi.listFleet({
        categoryId: categoryFilter,
        supplierId: supplierFilter,
        status: statusFilter,
      }),
    )
  }, [categoryFilter, supplierFilter, statusFilter])

  useEffect(() => {
    void loadMeta()
  }, [loadMeta])

  useEffect(() => {
    void loadFleet()
  }, [loadFleet])

  const categoryOptions = useMemo(
    () => categories.map((c) => ({ value: c.id, label: `${c.code} — ${c.name}` })),
    [categories],
  )

  const supplierOptions = useMemo(
    () => suppliers.map((s) => ({ value: s.id, label: s.name })),
    [suppliers],
  )

  const featureOptions = useMemo(
    () => features.map((f) => ({ value: f.id, label: f.name })),
    [features],
  )

  return (
    <div>
      <Space direction="vertical" style={{ width: '100%' }} size="middle">
        <Space wrap>
          <Button type="primary" onClick={() => { setEditing(null); setModalOpen(true) }}>
            Thêm xe
          </Button>
          <Select
            allowClear
            placeholder="Loại xe"
            style={{ width: 200 }}
            options={categoryOptions}
            value={categoryFilter}
            onChange={setCategoryFilter}
          />
          <Select
            allowClear
            placeholder="NCC"
            style={{ width: 200 }}
            options={supplierOptions}
            value={supplierFilter}
            onChange={setSupplierFilter}
          />
          <Select
            allowClear
            placeholder="Trạng thái"
            style={{ width: 160 }}
            options={[
              { value: 0, label: 'Active' },
              { value: 1, label: 'Maintenance' },
              { value: 2, label: 'Retired' },
            ]}
            value={statusFilter}
            onChange={setStatusFilter}
          />
        </Space>

        <Table
          rowKey="id"
          dataSource={vehicles}
          columns={[
            { title: 'Biển số', dataIndex: 'plateNumber', width: 120 },
            { title: 'Loại', dataIndex: 'categoryName' },
            { title: 'NCC', dataIndex: 'supplierName' },
            { title: 'Năm SX', dataIndex: 'yearOfManufacture', width: 90 },
            { title: 'Chỗ', dataIndex: 'capacity', width: 70 },
            {
              title: 'Trạng thái',
              dataIndex: 'status',
              width: 130,
              render: (s: VehicleStatus) => <VehicleStatusBadge status={s} />,
            },
            {
              title: 'Tiện ích',
              dataIndex: 'featureNames',
              render: (names: string[]) => names.join(', ') || '—',
            },
            {
              title: 'Thao tác',
              width: 280,
              render: (_, record) => (
                <Space wrap>
                  <Button size="small" onClick={() => { setEditing(record); setModalOpen(true) }}>
                    Sửa
                  </Button>
                  <Select
                    size="small"
                    style={{ width: 130 }}
                    value={record.status}
                    options={[
                      { value: 0, label: 'Active' },
                      { value: 1, label: 'Maintenance' },
                      { value: 2, label: 'Retired' },
                    ]}
                    onChange={async (status: VehicleStatus) => {
                      try {
                        await fleetApi.updateFleetStatus(record.id, status)
                        message.success('Đã cập nhật trạng thái')
                        await loadFleet()
                      } catch (e) {
                        message.error(apiErrorMessage(e))
                      }
                    }}
                  />
                  <Button
                    size="small"
                    danger
                    onClick={() =>
                      modal.confirm({
                        title: 'Xóa xe?',
                        onOk: async () => {
                          await fleetApi.deleteFleet(record.id)
                          message.success('Đã xóa')
                          await loadFleet()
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
      </Space>

      <Modal
        title={editing ? 'Sửa xe' : 'Thêm xe'}
        open={modalOpen}
        onCancel={() => setModalOpen(false)}
        footer={null}
        width={560}
        destroyOnHidden
      >
        <Form
          layout="vertical"
          key={editing?.id ?? 'new'}
          initialValues={
            editing
              ? {
                  plateNumber: editing.plateNumber,
                  yearOfManufacture: editing.yearOfManufacture,
                  capacity: editing.capacity,
                  categoryId: editing.categoryId,
                  supplierId: editing.supplierId,
                  featureIds: editing.featureIds,
                }
              : {
                  yearOfManufacture: new Date().getFullYear(),
                  capacity: 16,
                  featureIds: [],
                }
          }
          onFinish={async (v) => {
            try {
              const body = {
                plateNumber: v.plateNumber as string,
                yearOfManufacture: v.yearOfManufacture as number,
                capacity: v.capacity as number,
                categoryId: v.categoryId as string,
                supplierId: v.supplierId as string,
                featureIds: (v.featureIds as string[]) ?? [],
              }
              if (editing) {
                await fleetApi.updateFleet(editing.id, body)
                message.success('Đã cập nhật')
              } else {
                await fleetApi.createFleet(body)
                message.success('Đã tạo')
              }
              setModalOpen(false)
              await loadFleet()
            } catch (e) {
              message.error(apiErrorMessage(e))
            }
          }}
        >
          <Form.Item name="plateNumber" label="Biển số" rules={[{ required: true }]}>
            <Input />
          </Form.Item>
          <Form.Item name="categoryId" label="Loại xe" rules={[{ required: true }]}>
            <Select options={categoryOptions} showSearch optionFilterProp="label" />
          </Form.Item>
          <Form.Item name="supplierId" label="Nhà cung cấp" rules={[{ required: true }]}>
            <Select options={supplierOptions} showSearch optionFilterProp="label" />
          </Form.Item>
          <Form.Item name="yearOfManufacture" label="Năm sản xuất" rules={[{ required: true }]}>
            <InputNumber min={1990} max={new Date().getFullYear() + 1} style={{ width: '100%' }} />
          </Form.Item>
          <Form.Item name="capacity" label="Sức chứa" rules={[{ required: true }]}>
            <InputNumber min={1} style={{ width: '100%' }} />
          </Form.Item>
          <Form.Item name="featureIds" label="Tiện ích">
            <Select mode="multiple" options={featureOptions} allowClear />
          </Form.Item>
          {editing && (
            <Form.Item label="Ảnh xe">
              <Upload
                maxCount={1}
                beforeUpload={() => false}
                onChange={async (info) => {
                  const file = info.file.originFileObj ?? (info.file as unknown as File)
                  if (!file?.size) return
                  try {
                    await fleetApi.uploadFleetImage(editing.id, file)
                    message.success('Đã tải ảnh')
                    await loadFleet()
                  } catch (e) {
                    message.error(apiErrorMessage(e))
                  }
                }}
              >
                <Button icon={<UploadOutlined />}>Chọn ảnh</Button>
              </Upload>
              {editing.imagePath && (
                <img
                  src={fleetApi.fleetImageUrl(editing.imagePath)}
                  alt=""
                  style={{ marginTop: 8, maxWidth: 200, borderRadius: 8 }}
                />
              )}
            </Form.Item>
          )}
          <Button type="primary" htmlType="submit">
            Lưu
          </Button>
        </Form>
      </Modal>
    </div>
  )
}

