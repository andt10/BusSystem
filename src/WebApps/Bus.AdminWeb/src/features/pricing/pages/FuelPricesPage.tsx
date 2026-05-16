import { App, Button, DatePicker, Form, Input, InputNumber, Modal, Space, Table } from 'antd'
import dayjs from 'dayjs'
import { useCallback, useEffect, useState } from 'react'
import * as api from '../api/pricingApi'
import type { FuelPriceDto } from '../api/pricingApi'
import { apiErrorMessage } from '../../../shared/api/http'

export function FuelPricesPage() {
  const { message, modal } = App.useApp()
  const [items, setItems] = useState<FuelPriceDto[]>([])
  const [createModal, setCreateModal] = useState(false)

  const load = useCallback(async () => {
    setItems(await api.listFuelPrices())
  }, [])

  useEffect(() => {
    void load()
  }, [load])

  return (
    <Space direction="vertical" style={{ width: '100%' }} size="middle">
      <Button type="primary" onClick={() => setCreateModal(true)}>
        Nhập giá nhiên liệu mới
      </Button>
      <Table
        rowKey="id"
        dataSource={items}
        columns={[
          { title: 'Ngày', dataIndex: 'date' },
          {
            title: 'Giá / lít (VND)',
            dataIndex: 'pricePerLiter',
            render: (v: number) => v.toLocaleString('vi-VN'),
          },
          { title: 'Loại', dataIndex: 'fuelType' },
          { title: 'Nguồn', dataIndex: 'source' },
          {
            title: 'Ghi nhận lúc',
            dataIndex: 'createdAt',
            render: (v: string) => dayjs(v).format('DD/MM/YYYY HH:mm'),
          },
          {
            title: '',
            key: 'actions',
            width: 100,
            render: (_, record) => (
              <Button
                size="small"
                danger
                onClick={() =>
                  modal.confirm({
                    title: 'Xóa bản ghi giá nhiên liệu?',
                    onOk: async () => {
                      try {
                        await api.deleteFuelPrice(record.id)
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
            ),
          },
        ]}
      />

      <Modal
        title="Giá nhiên liệu mới"
        open={createModal}
        onCancel={() => setCreateModal(false)}
        footer={null}
        destroyOnClose
      >
        <Form
          layout="vertical"
          onFinish={async (v: {
            date: dayjs.Dayjs
            pricePerLiter: number
            fuelType: string
            source: string
          }) => {
            try {
              await api.createFuelPrice({
                date: v.date.format('YYYY-MM-DD'),
                pricePerLiter: v.pricePerLiter,
                fuelType: v.fuelType,
                source: v.source,
              })
              message.success('Đã lưu')
              setCreateModal(false)
              await load()
            } catch (e) {
              message.error(apiErrorMessage(e))
            }
          }}
        >
          <Form.Item name="date" label="Ngày" rules={[{ required: true }]} initialValue={dayjs()}>
            <DatePicker style={{ width: '100%' }} />
          </Form.Item>
          <Form.Item name="pricePerLiter" label="Giá / lít (VND)" rules={[{ required: true }]}>
            <InputNumber min={1} style={{ width: '100%' }} />
          </Form.Item>
          <Form.Item name="fuelType" label="Loại nhiên liệu" initialValue="RON95" rules={[{ required: true }]}>
            <Input />
          </Form.Item>
          <Form.Item name="source" label="Nguồn" initialValue="Manual" rules={[{ required: true }]}>
            <Input />
          </Form.Item>
          <Button type="primary" htmlType="submit" block>
            Lưu
          </Button>
        </Form>
      </Modal>
    </Space>
  )
}
