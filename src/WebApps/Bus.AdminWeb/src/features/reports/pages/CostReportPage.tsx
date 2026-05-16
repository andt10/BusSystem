import { Card, Col, DatePicker, Row, Space, Table, Typography } from 'antd'
import dayjs from 'dayjs'
import { useCallback, useEffect, useMemo, useState } from 'react'
import { ExportButtons } from '../components/ExportButtons'
import { SupplierCostStackedChart } from '../components/SupplierCostStackedChart'
import * as reportApi from '../api/reportApi'
import type { CostByRouteRow, CostBySupplierRow, SupplierMonthCost } from '../types/reportTypes'
import { formatVnd } from '../utils/timeRange'

export function CostReportPage() {
  const [year, setYear] = useState(dayjs().year())
  const [bySupplier, setBySupplier] = useState<CostBySupplierRow[]>([])
  const [byRoute, setByRoute] = useState<CostByRouteRow[]>([])
  const [stacked, setStacked] = useState<SupplierMonthCost[]>([])
  const [loading, setLoading] = useState(true)

  const load = useCallback(async () => {
    setLoading(true)
    const [s, r, st] = await Promise.all([
      reportApi.fetchCostBySupplier(year),
      reportApi.fetchCostByRoute(year),
      reportApi.fetchSupplierMonthlyCosts(year),
    ])
    setBySupplier(s)
    setByRoute(r)
    setStacked(st)
    setLoading(false)
  }, [year])

  useEffect(() => {
    void load()
  }, [load])

  const supplierTableRows = useMemo(
    () =>
      bySupplier.map((s) => ({
        key: s.supplierName,
        supplierName: s.supplierName,
        totalVnd: s.totalVnd,
        ...Object.fromEntries(s.byMonth.map((m) => [`m${m.month}`, m.costVnd])),
      })),
    [bySupplier],
  )

  const monthColumns = Array.from({ length: 12 }, (_, i) => ({
    title: `T${i + 1}`,
    dataIndex: `m${i + 1}`,
    render: (v: number | undefined) => (v != null ? formatVnd(v) : '—'),
    width: 110,
  }))

  return (
    <Space direction="vertical" size="large" style={{ width: '100%' }}>
      <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', flexWrap: 'wrap', gap: 12 }}>
        <Typography.Title level={3} style={{ marginTop: 0, marginBottom: 0 }}>
          Báo cáo chi phí
        </Typography.Title>
        <ExportButtons onExportExcel={() => reportApi.exportCostExcel(year)} />
      </div>
      <Space>
        <Typography.Text type="secondary">Năm:</Typography.Text>
        <DatePicker
          picker="year"
          value={dayjs(`${year}-01-01`)}
          onChange={(d) => d && setYear(d.year())}
          allowClear={false}
        />
      </Space>

      <SupplierCostStackedChart data={stacked} />

      <Row gutter={[16, 16]}>
        <Col xs={24} xl={12}>
          <Card title="Theo nhà cung cấp">
            <Table
              rowKey="supplierName"
              loading={loading}
              dataSource={bySupplier}
              size="small"
              pagination={false}
              columns={[
                { title: 'NCC', dataIndex: 'supplierName' },
                {
                  title: 'Tổng năm',
                  dataIndex: 'totalVnd',
                  render: (v: number) => formatVnd(v),
                },
              ]}
            />
          </Card>
        </Col>
        <Col xs={24} xl={12}>
          <Card title="Theo tuyến">
            <Table
              rowKey="routeName"
              loading={loading}
              dataSource={byRoute}
              size="small"
              pagination={false}
              columns={[
                { title: 'Tuyến', dataIndex: 'routeName' },
                { title: 'Loại', dataIndex: 'routeType' },
                { title: 'Chuyến', dataIndex: 'tripCount' },
                {
                  title: 'Tổng',
                  dataIndex: 'totalVnd',
                  render: (v: number) => formatVnd(v),
                },
              ]}
            />
          </Card>
        </Col>
      </Row>

      <Card title="Bảng chi phí NCC theo tháng">
        <Table
          loading={loading}
          dataSource={supplierTableRows}
          size="small"
          scroll={{ x: 1400 }}
          pagination={false}
          columns={[
            { title: 'NCC', dataIndex: 'supplierName', fixed: 'left', width: 140 },
            {
              title: 'Tổng',
              dataIndex: 'totalVnd',
              render: (v: number) => formatVnd(v),
              width: 130,
            },
            ...monthColumns,
          ]}
        />
      </Card>
    </Space>
  )
}
