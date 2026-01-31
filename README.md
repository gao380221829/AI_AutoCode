# 微服务电商系统

## 技术栈

- **前端**: Vue 2 + Element UI
- **后端**: .NET 6 + ASP.NET Core
- **数据库**: GaussDB (基于PostgreSQL)
- **缓存**: Redis
- **容器化**: Docker + Docker Compose
- **API网关**: Ocelot

## 项目结构

```
ecommerce-system/
├── frontend/              # Vue2前端项目
├── backend/               # .NET后端微服务
│   ├── GatewayService/    # API网关
│   ├── ProductService/    # 商品服务
│   ├── OrderService/      # 订单服务
│   └── UserService/       # 用户服务
├── database/              # 数据库脚本
└── docker-compose.yml     # 容器编排配置
```

## 快速开始

### 前置要求

- Docker & Docker Compose
- .NET 6 SDK
- Node.js 14+

### 启动项目

1. 克隆项目
2. 启动所有服务:
```bash
docker-compose up -d
```

3. 访问应用:
   - 前端: http://localhost:3000
   - API网关: http://localhost:8000
   - 商品服务: http://localhost:8001
   - 订单服务: http://localhost:8002
   - 用户服务: http://localhost:8003

### 本地开发

#### 前端
```bash
cd frontend
npm install
npm run serve
```

#### 后端
```bash
cd backend/GatewayService
dotnet run

cd backend/ProductService
dotnet run

cd backend/OrderService
dotnet run

cd backend/UserService
dotnet run
```

## 微服务说明

### GatewayService
API网关服务，负责请求路由和负载均衡

### ProductService
商品管理服务，包含商品增删改查功能

### OrderService
订单管理服务，处理订单创建、查询等

### UserService
用户管理服务，处理用户注册、登录等

## API文档

启动后访问各服务的Swagger文档:
- Gateway: http://localhost:8000/swagger
- Product: http://localhost:8001/swagger
- Order: http://localhost:8002/swagger
- User: http://localhost:8003/swagger
