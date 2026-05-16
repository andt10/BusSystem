import { App, Button, Space } from 'antd'
import { useState } from 'react'
import { apiErrorMessage } from '../../../shared/api/http'

type Props = {
  onExportExcel?: () => Promise<void>
  onExportPdf?: () => Promise<void>
  excelLabel?: string
  pdfLabel?: string
}

export function ExportButtons({
  onExportExcel,
  onExportPdf,
  excelLabel = 'Xuất Excel',
  pdfLabel = 'Xuất PDF',
}: Props) {
  const { message } = App.useApp()
  const [loadingExcel, setLoadingExcel] = useState(false)
  const [loadingPdf, setLoadingPdf] = useState(false)

  const run = async (kind: 'excel' | 'pdf', fn?: () => Promise<void>) => {
    if (!fn) return
    const setLoading = kind === 'excel' ? setLoadingExcel : setLoadingPdf
    setLoading(true)
    try {
      await fn()
      message.success(kind === 'excel' ? 'Đã tải file Excel' : 'Đã tải file PDF')
    } catch (e) {
      message.error(apiErrorMessage(e, 'Xuất file thất bại'))
    } finally {
      setLoading(false)
    }
  }

  return (
    <Space wrap>
      {onExportExcel && (
        <Button loading={loadingExcel} onClick={() => void run('excel', onExportExcel)}>
          {excelLabel}
        </Button>
      )}
      {onExportPdf && (
        <Button loading={loadingPdf} onClick={() => void run('pdf', onExportPdf)}>
          {pdfLabel}
        </Button>
      )}
    </Space>
  )
}
