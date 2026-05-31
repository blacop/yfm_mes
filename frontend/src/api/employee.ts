import http from './http'

export interface EmployeeDto {
  id: number
  orgCode: string
  orgDisplay: string
  code: string
  name: string
  gender: string | null
  departmentId: number
  departmentName: string | null
  employmentType: string | null
  phone: string | null
  status: number
  createAt: string
}

export interface EmployeeFormDto {
  orgCode: string
  code: string
  name: string
  gender: string | null
  departmentId: number
  employmentType: string | null
  phone: string | null
}

export interface EmployeePageQry {
  pageIndex?: number
  pageSize?: number
  status?: string
  keyword?: string
  departmentId?: number | null
}

export const empApi = {
  paged: (q: EmployeePageQry) => http.get<any>('/employee', { params: q }),
  getById: (id: number) => http.get<any>(`/employee/${id}`),
  create: (dto: EmployeeFormDto) => http.post<any>('/employee', dto),
  update: (id: number, dto: EmployeeFormDto) => http.put<any>(`/employee/${id}`, dto),
  delete: (id: number) => http.delete<any>(`/employee/${id}`),
  audit: (id: number) => http.put<any>(`/employee/${id}/audit`, {}),
  reject: (id: number) => http.put<any>(`/employee/${id}/reject`, {}),
  enable: (id: number) => http.put<any>(`/employee/${id}/enable`, {}),
  disable: (id: number) => http.put<any>(`/employee/${id}/disable`, {}),
}
