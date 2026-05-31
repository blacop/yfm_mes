import http from './http'

export interface DepartmentDto {
  id: number
  orgCode: string
  orgName: string
  orgDisplay: string
  code: string
  name: string
  altName?: string
  isLeaf: boolean
  parentId?: number
  parentName?: string
  status: number   // 0=Draft 1=Active 2=Inactive
  createAt: string
}

export interface DepartmentTreeNode {
  id: number
  label: string
  code: string
  name: string
  status: number
  children: DepartmentTreeNode[]
}

export interface DepartmentFormDto {
  orgCode: string
  orgName: string
  code: string
  name: string
  altName?: string
  parentId?: number | null
  isLeaf: boolean
  sortOrder: number
}

export interface DepartmentPageQry {
  pageIndex?: number
  pageSize?: number
  status?: string
  keyword?: string
  parentId?: number | null
}

export const deptApi = {
  tree: (): Promise<{ data: DepartmentTreeNode[] }> =>
    http.get('/department/tree'),

  paged: (qry: DepartmentPageQry): Promise<{ data: { items: DepartmentDto[]; total: number } }> =>
    http.get('/department', { params: qry }),

  getById: (id: number): Promise<{ data: DepartmentDto }> =>
    http.get(`/department/${id}`),

  create: (dto: DepartmentFormDto): Promise<{ data: number }> =>
    http.post('/department', dto),

  update: (id: number, dto: DepartmentFormDto): Promise<void> =>
    http.put(`/department/${id}`, dto),

  delete: (id: number): Promise<void> =>
    http.delete(`/department/${id}`),

  audit:   (id: number): Promise<void> => http.put(`/department/${id}/audit`),
  reject:  (id: number): Promise<void> => http.put(`/department/${id}/reject`),
  enable:  (id: number): Promise<void> => http.put(`/department/${id}/enable`),
  disable: (id: number): Promise<void> => http.put(`/department/${id}/disable`),
}
