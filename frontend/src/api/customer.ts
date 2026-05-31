import http from './http'

export interface CustomerDto {
  id: number
  orgCode: string
  orgName: string
  orgDisplay: string
  code: string
  name: string
  contactName: string | null
  phone: string | null
  address: string | null
  remark: string | null
  status: number
  createAt: string
  createBy: string
  createName: string
  updateAt: string
  updateBy: string
  updateName: string
}

export interface CustomerFormDto {
  orgCode: string
  orgName: string
  code: string
  name: string
  contactName?: string | null
  phone?: string | null
  address?: string | null
  remark?: string | null
}

export interface CustomerPageQry {
  pageIndex?: number
  pageSize?: number
  status?: string
  code?: string
  name?: string
  orgCode?: string
  createName?: string
  updateName?: string
}

export const customerApi = {
  paged: (q: CustomerPageQry) => http.get<any>('/customer', { params: q }),
  getById: (id: number) => http.get<any>(`/customer/${id}`),
  create: (dto: CustomerFormDto) => http.post<any>('/customer', dto),
  update: (id: number, dto: CustomerFormDto) => http.put<any>(`/customer/${id}`, dto),
  delete: (id: number) => http.delete<any>(`/customer/${id}`),
  audit:   (id: number) => http.put<any>(`/customer/${id}/audit`, {}),
  reject:  (id: number) => http.put<any>(`/customer/${id}/reject`, {}),
  enable:  (id: number) => http.put<any>(`/customer/${id}/enable`, {}),
  disable: (id: number) => http.put<any>(`/customer/${id}/disable`, {}),
}
