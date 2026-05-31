import http from './http'

export interface ProductionTaskDto {
  id: number
  processCardNo: string
  taskStatus: string
  materialName: string
  spec: string
  materialCode: string
  assignedAt: string | null
  process: string
  inspectionStatus: string
  department: string | null
  machine: string | null
  finishedQty: number | null
}

export interface ProductionTaskPageQry {
  pageIndex?: number
  pageSize?: number
  statusFilter?: string
  processCardNo?: string
  taskStatus?: string
  materialName?: string
  spec?: string
  materialCode?: string
  process?: string
  inspectionStatus?: string
}

export const productionTaskApi = {
  paged:    (q: ProductionTaskPageQry) => http.get<any>('/production-task', { params: q }),
  start:    (id: number) => http.put<any>(`/production-task/${id}/start`, {}),
  complete: (id: number) => http.put<any>(`/production-task/${id}/complete`, {}),
}
