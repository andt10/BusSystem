import { App, Button, DatePicker, Form, Input, InputNumber, Modal, Select, Space, Table } from 'antd'
import dayjs from 'dayjs'
import { useCallback, useEffect, useState } from 'react'
import * as api from '../api/pricingApi'
import type { PricingRuleDto, RouteTypeEnum, VehicleTypeEnum } from '../api/pricingApi'
import { apiErrorMessage } from '../../../shared/api/http'

const routeTypeOptions = [
  { value: null, label: 'Mọi loại tuyến' },
  { value: 0, label: 'Daily' },
  { value: 1, label: 'OT' },
  { value: 2, label: 'ShuttleBus' },
]

const vehicleTypeOptions = [
  { value: 0, label: 'StandardBus' },
  { value: 1, label: 'MiniBus' },
  { value: 2, label: 'Van' },
]

export function PricingRulesPage() {
  const { message, modal } = App.useApp()
  const [items, setItems] = useState<PricingRuleDto[]>([])
  const [createModal, setCreateModal] = useState(false)
  const [editRow, setEditRow] = useState<PricingRuleDto | null>(null)

  const load = useCallback(async () => {
    setItems(await api.listPricingRules())
  }, [])

  useEffect(() => {
    void load()
  }, [load])

  const ruleForm = (onDone: () => void, initial?: PricingRuleDto) => (
    <Form
      layout="vertical"
      key={initial?.id ?? 'new'}
      initialValues={
        initial
          ? {
              name: initial.name,
              supplierId: initial.supplierId ?? undefined,
              routeType: initial.routeType,
              vehicleType: initial.vehicleType,
              minDistanceKm: initial.minDistanceKm ?? undefined,
              maxDistanceKm: initial.maxDistanceKm ?? undefined,
              ratePerKmVnd: initial.ratePerKmVnd,
              fuelAdjustmentCoefficient: initial.fuelAdjustmentCoefficient,
              effectiveFrom: dayjs(initial.effectiveFrom),
              effectiveTo: initial.effectiveTo ? dayjs(initial.effectiveTo) : undefined,
            }
          : {
              vehicleType: 0 as VehicleTypeEnum,
              fuelAdjustmentCoefficient: 1,
              effectiveFrom: dayjs('2020-01-01'),
            }
      }
      onFinish={async (v: {
        name: string
        supplierId?: string
        routeType: RouteTypeEnum | null
        vehicleType: VehicleTypeEnum
        minDistanceKm?: number
        maxDistanceKm?: number
        ratePerKmVnd: number
        fuelAdjustmentCoefficient: number
        effectiveFrom: dayjs.Dayjs
        effectiveTo?: dayjs.Dayjs
      }) => {
        try {
          const body = {
            name: v.name,
            supplierId: v.supplierId || null,
            routeType: v.routeType,
            vehicleType: v.vehicleType,
            minDistanceKm: v.minDistanceKm ?? null,
            maxDistanceKm: v.maxDistanceKm ?? null,
            ratePerKmVnd: v.ratePerKmVnd,
            fuelAdjustmentCoefficient: v.fuelAdjustmentCoefficient,
            effectiveFrom: v.effectiveFrom.format('YYYY-MM-DD'),
            effectiveTo: v.effectiveTo?.format('YYYY-MM-DD') ?? null,
          }
          if (initial) {
            await api.updatePricingRule(initial.id, body)
            message.success('Đã cập nhật')
          } else {
            await api.createPricingRule(body)
            message.success('Đã tạo')
          }
          onDone()
          await load()
        } catch (e) {
          message.error(apiErrorMessage(e))
        }
      }}
    >
      <Form.Item name="name" label="Tên quy tắc" rules={[{ required: true }]}>
        <Input />
      </Form.Item>
      <Form.Item name="supplierId" label="SupplierId (để trống = quy tắc chung)">
        <Input placeholder="Guid NCC" />
      </Form.Item>
      <Form.Item name="routeType" label="Loại tuyến">
        <Select options={routeTypeOptions} allowClear />
      </Form.Item>
      <Form.Item name="vehicleType" label="Loại xe" rules={[{ required: true }]}>
        <Select options={vehicleTypeOptions} />
      </Form.Item>
      <Form.Item name="minDistanceKm" label="Km tối thiểu">
        <InputNumber min={0} style={{ width: '100%' }} />
      </Form.Item>
      <Form.Item name="maxDistanceKm" label="Km tối đa">
        <InputNumber min={0} style={{ width: '100%' }} />
      </Form.Item>
      <Form.Item name="ratePerKmVnd" label="Đơn giá / km (VND)" rules={[{ required: true }]}>
        <InputNumber min={0} style={{ width: '100%' }} />
      </Form.Item>
      <Form.Item name="fuelAdjustmentCoefficient" label="Hệ số nhiên liệu" rules={[{ required: true }]}>
        <InputNumber min={0.01} step={0.01} style={{ width: '100%' }} />
      </Form.Item>
      <Form.Item name="effectiveFrom" label="Hiệu lực từ" rules={[{ required: true }]}>
        <DatePicker style={{ width: '100%' }} />
      </Form.Item>
      <Form.Item name="effectiveTo" label="Hiệu lực đến">
        <DatePicker style={{ width: '100%' }} />
      </Form.Item>
      <Button type="primary" htmlType="submit" block>
        Lưu
      </Button>
    </Form>
  )

  return (
    <Space direction="vertical" style={{ width: '100%' }} size="middle">
      <Button type="primary" onClick={() => setCreateModal(true)}>
        Thêm quy tắc giá
      </Button>
      <Table
        rowKey="id"
        dataSource={items}
        columns={[
          { title: 'Tên', dataIndex: 'name' },
          {
            title: 'NCC',
            dataIndex: 'supplierId',
            render: (v: string | null) => v ?? '—',
            ellipsis: true,
          },
          {
            title: 'Tuyến',
            dataIndex: 'routeType',
            render: (v: RouteTypeEnum | null) => api.routeTypeLabel(v),
          },
          {
            title: 'Xe',
            dataIndex: 'vehicleType',
            render: (v: VehicleTypeEnum) => api.vehicleTypeLabel(v),
          },
          {
            title: 'Đơn giá/km',
            dataIndex: 'ratePerKmVnd',
            render: (v: number) => v.toLocaleString('vi-VN'),
          },
          { title: 'Hệ số NL', dataIndex: 'fuelAdjustmentCoefficient' },
          { title: 'Từ', dataIndex: 'effectiveFrom' },
          {
            title: '',
            key: 'actions',
            width: 140,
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
                      title: 'Xóa quy tắc?',
                      onOk: async () => {
                        try {
                          await api.deletePricingRule(record.id)
                          message.success('Đã xóa')
                          await load()
                        } catch (e) {
                          message.error(apiErrorMessage(e))
                        }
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
        title="Quy tắc giá mới"
        open={createModal}
        onCancel={() => setCreateModal(false)}
        footer={null}
        destroyOnClose
      >
        {ruleForm(() => setCreateModal(false))}
      </Modal>

      <Modal
        title="Sửa quy tắc giá"
        open={!!editRow}
        onCancel={() => setEditRow(null)}
        footer={null}
        destroyOnClose
      >
        {editRow && ruleForm(() => setEditRow(null), editRow)}
      </Modal>
    </Space>
  )
}
