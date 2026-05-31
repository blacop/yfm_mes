# 快速启动指南

## 前置条件

| 工具 | 版本 | 安装 |
|------|------|------|
| .NET SDK | 8.0+ | https://dot.net |
| Node.js | 18+ | https://nodejs.org |
| Docker | 任意 | https://docker.com |

## 1. 启动 PostgreSQL

```bash
docker-compose up -d
```

## 2. 启动后端

```bash
# 安装 EF Core 工具（首次）
dotnet tool install --global dotnet-ef

# 创建初始迁移
dotnet ef migrations add InitialCreate --project src/YFM.Infrastructure --startup-project src/YFM.API

# 应用迁移
dotnet ef database update --project src/YFM.Infrastructure --startup-project src/YFM.API

# 启动 API（Swagger: http://localhost:5000/swagger）
dotnet run --project src/YFM.API
```

## 3. 启动前端

```bash
cd frontend
npm install   # 已执行过可跳过
npm run dev   # http://localhost:5173
```

## 项目结构

```
YFM.MES/
├── src/
│   ├── YFM.Domain/          # 实体、枚举、仓储接口
│   ├── YFM.Application/     # CQRS Commands/Queries、MediatR、FluentValidation
│   ├── YFM.Infrastructure/  # EF Core、JWT、仓储实现
│   └── YFM.API/             # Controllers、Middleware、Program.cs
├── frontend/                # Vue 3 + Element Plus
│   └── src/
│       ├── layouts/         # 主布局（侧边栏 + 多页签）
│       ├── views/           # 页面（部门、员工、系统参数...）
│       ├── components/      # CrudToolbar、StatusTabs 通用组件
│       ├── stores/          # Pinia（auth、tabs）
│       └── api/             # axios 封装
├── docker-compose.yml       # PostgreSQL
└── SETUP.md
```

## 下一步：添加新模块

以"物料管理"为例：

1. **Domain**：`Entities/Material/Material.cs` 继承 `AuditableEntity`
2. **Infrastructure**：`Configurations/MaterialConfiguration.cs`
3. **Application**：`Features/Materials/Commands/` + `Queries/`
4. **API**：`Controllers/MaterialController.cs` 继承 `BaseController`
5. **Frontend**：`views/material/MaterialView.vue` 复制 DepartmentView 改字段
6. 在 `Sidebar.vue` 的 menus 数组里追加菜单项
7. 在 `router/index.ts` 里追加路由
