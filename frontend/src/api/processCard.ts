import http from './http'

export interface ProcessCardDto {
  id: number
  cardNo: string
  mergeNo: string | null
  materialCode: string
  materialName: string
  spec: string
  processRoute: string
  quantity: number
  printStatus: number
  isFinished: boolean
  workshop: string
  cardType: string
  cardDate: string
  createAt: string
}

export interface ProcessCardPageQry {
  pageIndex?: number
  pageSize?: number
  cardType?: string
  printStatusFilter?: string
  workshop?: string
  dateFrom?: string
  dateTo?: string
  cardNo?: string
  mergeNo?: string
  materialCode?: string
  materialName?: string
  spec?: string
  processRoute?: string
}

export const processCardApi = {
  paged: (q: ProcessCardPageQry) => http.get<any>('/process-card', { params: q }),
  finish:   (id: number) => http.put<any>(`/process-card/${id}/finish`, {}),
  unfinish: (id: number) => http.put<any>(`/process-card/${id}/unfinish`, {}),
  print:    (ids: number[]) => http.put<any>('/process-card/print', ids),
}
