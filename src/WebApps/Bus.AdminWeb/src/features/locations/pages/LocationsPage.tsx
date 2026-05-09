import { App, Button, Form, Input, InputNumber, Modal, Select, Space, Table, Tabs } from 'antd'
import { useCallback, useEffect, useState } from 'react'
import * as api from '../api/locationApi'
import type { DistrictDto, PickupPointDto, WaypointDto } from '../api/locationApi'
import { apiErrorMessage } from '../../../shared/api/http'

export function LocationsPage() {
  const { message, modal } = App.useApp()
  const [districts, setDistricts] = useState<DistrictDto[]>([])
  const [pickups, setPickups] = useState<PickupPointDto[]>([])
  const [waypoints, setWaypoints] = useState<WaypointDto[]>([])
  const [districtFilter, setDistrictFilter] = useState<string | undefined>()
  const [pickupForWaypoints, setPickupForWaypoints] = useState<string | undefined>()
  const [districtModal, setDistrictModal] = useState(false)
  const [pickupModal, setPickupModal] = useState(false)
  const [waypointModal, setWaypointModal] = useState(false)

  const loadDistricts = useCallback(async () => {
    const d = await api.listDistricts()
    setDistricts(d)
  }, [])

  const loadPickups = useCallback(async () => {
    const p = await api.listPickupPoints(districtFilter)
    setPickups(p)
  }, [districtFilter])

  const loadWaypoints = useCallback(async () => {
    if (!pickupForWaypoints) {
      setWaypoints([])
      return
    }
    const w = await api.listWaypoints(pickupForWaypoints)
    setWaypoints(w)
  }, [pickupForWaypoints])

  useEffect(() => {
    void loadDistricts()
  }, [loadDistricts])

  useEffect(() => {
    void loadPickups()
  }, [loadPickups])

  useEffect(() => {
    void loadWaypoints()
  }, [loadWaypoints])

  return (
    <div>
      <Tabs
        items={[
          {
            key: 'districts',
            label: 'Quận / huyện',
            children: (
              <Space direction="vertical" style={{ width: '100%' }} size="middle">
                <Button type="primary" onClick={() => setDistrictModal(true)}>
                  Thêm quận/huyện
                </Button>
                <Table
                  rowKey="id"
                  dataSource={districts}
                  columns={[
                    { title: 'Tên', dataIndex: 'name' },
                    { title: 'Id', dataIndex: 'id', ellipsis: true },
                    {
                      title: 'Thao tác',
                      key: 'actions',
                      width: 120,
                      render: (_, record: DistrictDto) => (
                        <Button
                          danger
                          onClick={() =>
                            modal.confirm({
                              title: 'Xóa quận/huyện?',
                              content: `Bạn có chắc muốn xóa "${record.name}" không?`,
                              okText: 'Xóa',
                              cancelText: 'Hủy',
                              okButtonProps: { danger: true },
                              onOk: async () => {
                                try {
                                  await api.deleteDistrict(record.id)
                                  message.success('Đã xóa')
                                  await Promise.all([loadDistricts(), loadPickups(), loadWaypoints()])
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
              </Space>
            ),
          },
          {
            key: 'pickups',
            label: 'Điểm đón',
            children: (
              <Space direction="vertical" style={{ width: '100%' }} size="middle">
                <Space wrap>
                  <Select
                    allowClear
                    placeholder="Lọc theo quận/huyện"
                    style={{ minWidth: 220 }}
                    options={districts.map((d) => ({ value: d.id, label: d.name }))}
                    value={districtFilter}
                    onChange={(v) => setDistrictFilter(v)}
                  />
                  <Button type="primary" onClick={() => setPickupModal(true)}>
                    Thêm điểm đón
                  </Button>
                </Space>
                <Table
                  rowKey="id"
                  dataSource={pickups}
                  columns={[
                    { title: 'Tên', dataIndex: 'name' },
                    { title: 'DistrictId', dataIndex: 'districtId', ellipsis: true },
                    { title: 'Id', dataIndex: 'id', ellipsis: true },
                  ]}
                />
              </Space>
            ),
          },
          {
            key: 'waypoints',
            label: 'Waypoint',
            children: (
              <Space direction="vertical" style={{ width: '100%' }} size="middle">
                <Space wrap>
                  <Select
                    placeholder="Chọn điểm đón"
                    style={{ minWidth: 280 }}
                    options={pickups.map((p) => ({ value: p.id, label: p.name }))}
                    value={pickupForWaypoints}
                    onChange={(v) => setPickupForWaypoints(v)}
                    showSearch
                    optionFilterProp="label"
                  />
                  <Button type="primary" disabled={!pickupForWaypoints} onClick={() => setWaypointModal(true)}>
                    Thêm waypoint
                  </Button>
                </Space>
                <Table
                  rowKey="id"
                  dataSource={waypoints}
                  columns={[
                    { title: 'Thứ tự', dataIndex: 'sequence', width: 90 },
                    { title: 'Vĩ độ', dataIndex: 'latitude' },
                    { title: 'Kinh độ', dataIndex: 'longitude' },
                  ]}
                />
              </Space>
            ),
          },
        ]}
      />

      <Modal
        title="Thêm quận/huyện"
        open={districtModal}
        onCancel={() => setDistrictModal(false)}
        footer={null}
        destroyOnHidden
      >
        <Form
          layout="vertical"
          onFinish={async (v: { name: string }) => {
            try {
              await api.createDistrict(v.name)
              message.success('Đã tạo')
              setDistrictModal(false)
              await loadDistricts()
            } catch (e) {
              message.error(apiErrorMessage(e))
            }
          }}
        >
          <Form.Item name="name" label="Tên" rules={[{ required: true }]}>
            <Input />
          </Form.Item>
          <Button type="primary" htmlType="submit">
            Lưu
          </Button>
        </Form>
      </Modal>

      <Modal
        title="Thêm điểm đón"
        open={pickupModal}
        onCancel={() => setPickupModal(false)}
        footer={null}
        destroyOnHidden
      >
        <Form
          layout="vertical"
          onFinish={async (v: { districtId: string; name: string }) => {
            try {
              await api.createPickupPoint(v.districtId, v.name)
              message.success('Đã tạo')
              setPickupModal(false)
              await loadPickups()
            } catch (e) {
              message.error(apiErrorMessage(e))
            }
          }}
        >
          <Form.Item name="districtId" label="Quận/huyện" rules={[{ required: true }]}>
            <Select options={districts.map((d) => ({ value: d.id, label: d.name }))} />
          </Form.Item>
          <Form.Item name="name" label="Tên điểm đón" rules={[{ required: true }]}>
            <Input />
          </Form.Item>
          <Button type="primary" htmlType="submit">
            Lưu
          </Button>
        </Form>
      </Modal>

      <Modal
        title="Thêm waypoint"
        open={waypointModal}
        onCancel={() => setWaypointModal(false)}
        footer={null}
        destroyOnHidden
      >
        <Form
          layout="vertical"
          initialValues={{ sequence: 0 }}
          onFinish={async (v: {
            latitude: number
            longitude: number
            sequence: number
          }) => {
            if (!pickupForWaypoints) return
            try {
              await api.createWaypoint({
                pickupPointId: pickupForWaypoints,
                latitude: v.latitude,
                longitude: v.longitude,
                sequence: v.sequence,
              })
              message.success('Đã tạo')
              setWaypointModal(false)
              await loadWaypoints()
            } catch (e) {
              message.error(apiErrorMessage(e))
            }
          }}
        >
          <Form.Item name="latitude" label="Vĩ độ" rules={[{ required: true }]}>
            <InputNumber style={{ width: '100%' }} step={0.000001} />
          </Form.Item>
          <Form.Item name="longitude" label="Kinh độ" rules={[{ required: true }]}>
            <InputNumber style={{ width: '100%' }} step={0.000001} />
          </Form.Item>
          <Form.Item name="sequence" label="Thứ tự" rules={[{ required: true }]}>
            <InputNumber style={{ width: '100%' }} />
          </Form.Item>
          <Button type="primary" htmlType="submit">
            Lưu
          </Button>
        </Form>
      </Modal>
    </div>
  )
}
