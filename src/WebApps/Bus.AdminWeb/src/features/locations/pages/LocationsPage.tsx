import { App, Button, Form, Input, InputNumber, Modal, Select, Space, Table, Tabs } from 'antd'
import { useCallback, useEffect, useState } from 'react'
import * as api from '../api/locationApi'
import type { DistrictDto, PickupPointDto, WaypointDto } from '../api/locationApi'
import { apiErrorMessage } from '../../../shared/api/http'

type EditDistrict = DistrictDto | null
type EditPickup = PickupPointDto | null
type EditWaypoint = WaypointDto | null

export function LocationsPage() {
  const { message, modal } = App.useApp()
  const [districts, setDistricts] = useState<DistrictDto[]>([])
  const [pickups, setPickups] = useState<PickupPointDto[]>([])
  const [waypoints, setWaypoints] = useState<WaypointDto[]>([])
  const [districtFilter, setDistrictFilter] = useState<string | undefined>()
  const [pickupForWaypoints, setPickupForWaypoints] = useState<string | undefined>()
  const [districtModal, setDistrictModal] = useState(false)
  const [editDistrict, setEditDistrict] = useState<EditDistrict>(null)
  const [pickupModal, setPickupModal] = useState(false)
  const [editPickup, setEditPickup] = useState<EditPickup>(null)
  const [waypointModal, setWaypointModal] = useState(false)
  const [editWaypoint, setEditWaypoint] = useState<EditWaypoint>(null)

  const loadDistricts = useCallback(async () => {
    setDistricts(await api.listDistricts())
  }, [])

  const loadPickups = useCallback(async () => {
    setPickups(await api.listPickupPoints(districtFilter))
  }, [districtFilter])

  const loadWaypoints = useCallback(async () => {
    if (!pickupForWaypoints) {
      setWaypoints([])
      return
    }
    setWaypoints(await api.listWaypoints(pickupForWaypoints))
  }, [pickupForWaypoints])

  const reloadAll = useCallback(async () => {
    await Promise.all([loadDistricts(), loadPickups(), loadWaypoints()])
  }, [loadDistricts, loadPickups, loadWaypoints])

  useEffect(() => {
    void loadDistricts()
  }, [loadDistricts])

  useEffect(() => {
    void loadPickups()
  }, [loadPickups])

  useEffect(() => {
    void loadWaypoints()
  }, [loadWaypoints])

  const confirmDelete = (title: string, content: string, onOk: () => Promise<void>) =>
    modal.confirm({
      title,
      content,
      okText: 'Xóa',
      cancelText: 'Hủy',
      okButtonProps: { danger: true },
      onOk: async () => {
        try {
          await onOk()
          message.success('Đã xóa')
          await reloadAll()
        } catch (e) {
          message.error(apiErrorMessage(e))
        }
      },
    })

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
                    {
                      title: 'Thao tác',
                      key: 'actions',
                      width: 160,
                      render: (_, record: DistrictDto) => (
                        <Space>
                          <Button size="small" onClick={() => setEditDistrict(record)}>
                            Sửa
                          </Button>
                          <Button
                            size="small"
                            danger
                            onClick={() =>
                              confirmDelete('Xóa quận/huyện?', `Xóa "${record.name}"?`, async () => {
                                await api.deleteDistrict(record.id)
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
                    {
                      title: 'Quận/huyện',
                      dataIndex: 'districtId',
                      render: (id: string) => districts.find((d) => d.id === id)?.name ?? id,
                    },
                    {
                      title: 'Thao tác',
                      key: 'actions',
                      width: 160,
                      render: (_, record: PickupPointDto) => (
                        <Space>
                          <Button size="small" onClick={() => setEditPickup(record)}>
                            Sửa
                          </Button>
                          <Button
                            size="small"
                            danger
                            onClick={() =>
                              confirmDelete('Xóa điểm đón?', `Xóa "${record.name}"?`, async () => {
                                await api.deletePickupPoint(record.id)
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
                    {
                      title: 'Thao tác',
                      key: 'actions',
                      width: 160,
                      render: (_, record: WaypointDto) => (
                        <Space>
                          <Button size="small" onClick={() => setEditWaypoint(record)}>
                            Sửa
                          </Button>
                          <Button
                            size="small"
                            danger
                            onClick={() =>
                              confirmDelete('Xóa waypoint?', 'Bạn có chắc muốn xóa waypoint này?', async () => {
                                await api.deleteWaypoint(record.id)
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
        title="Sửa quận/huyện"
        open={editDistrict !== null}
        onCancel={() => setEditDistrict(null)}
        footer={null}
        destroyOnHidden
      >
        {editDistrict && (
          <Form
            layout="vertical"
            initialValues={{ name: editDistrict.name }}
            onFinish={async (v: { name: string }) => {
              try {
                await api.updateDistrict(editDistrict.id, v.name)
                message.success('Đã cập nhật')
                setEditDistrict(null)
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
        )}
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
        title="Sửa điểm đón"
        open={editPickup !== null}
        onCancel={() => setEditPickup(null)}
        footer={null}
        destroyOnHidden
      >
        {editPickup && (
          <Form
            layout="vertical"
            initialValues={{ districtId: editPickup.districtId, name: editPickup.name }}
            onFinish={async (v: { districtId: string; name: string }) => {
              try {
                await api.updatePickupPoint(editPickup.id, v.districtId, v.name)
                message.success('Đã cập nhật')
                setEditPickup(null)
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
        )}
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
          onFinish={async (v: { latitude: number; longitude: number; sequence: number }) => {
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

      <Modal
        title="Sửa waypoint"
        open={editWaypoint !== null}
        onCancel={() => setEditWaypoint(null)}
        footer={null}
        destroyOnHidden
      >
        {editWaypoint && (
          <Form
            layout="vertical"
            initialValues={{
              latitude: editWaypoint.latitude,
              longitude: editWaypoint.longitude,
              sequence: editWaypoint.sequence,
            }}
            onFinish={async (v: { latitude: number; longitude: number; sequence: number }) => {
              try {
                await api.updateWaypoint(editWaypoint.id, v)
                message.success('Đã cập nhật')
                setEditWaypoint(null)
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
        )}
      </Modal>
    </div>
  )
}
