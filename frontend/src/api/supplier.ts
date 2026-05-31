import http from './http'

export interface SupplierDto {
  id: number
  code: string
  name: string
  contactName: string | null
  phone: string | null
  address: string | null
  remark: string | null
  status: number
  isAudited: boolean
  auditedAt: string | null
  createAt: string
  createBy: string
  createName: string
  updateAt: string
  updateBy: string
  updateName: string
}

export interface SupplierFormDto {
  code: string
  name: string
  contactName?: string | null
  phone?: string | null
  address?: string | null
  remark?: string | null
}

export interface SupplierPageQry {
  pageIndex?: number
  pageSize?: number
  status?: string
  code?: string
  name?: string
  createName?: string
  updateName?: string
}

export const supplierApi = {
  paged: (q: SupplierPageQry) => http.get<any>('/supplier', { params: q }),
  getById: (id: number) => http.get<any>(`/supplier/${id}`),
  create: (dto: SupplierFormDto) => http.post<any>('/supplier', dto),
  update: (id: number, dto: SupplierFormDto) => http.put<any>(`/supplier/${id}`, dto),
  delete: (id: number) => http.delete<any>(`/supplier/${id}`),
  audit:   (id: number) => http.put<any>(`/supplier/${id}/audit`, {}),
  reject:  (id: number) => http.put<any>(`/supplier/${id}/reject`, {}),
  enable:  (id: number) => http.put<any>(`/supplier/${id}/enable`, {}),
  disable: (id: number) => http.put<any>(`/supplier/${id}/disable`, {}),
}
