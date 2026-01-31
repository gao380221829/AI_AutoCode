# 部署指南

## 前置要求

- Docker 20.10+
- Docker Compose 1.29+
- 至少 4GB 可用内存
- 至少 10GB 可用磁盘空间

## 快速部署

### 1. 使用 Docker Compose 一键部署

```bash
# 克隆项目
git clone <repository-url>
cd ecommerce-system

# 启动所有服务
docker-compose up -d

# 查看服务状态
docker-compose ps

# 查看日志
docker-compose logs -f

# 停止服务
docker-compose down

# 停止服务并删除数据
docker-compose down -v
```

### 2. 访问应用

部署完成后，可通过以下地址访问：

- **前端应用**: http://localhost:3000
- **API网关**: http://localhost:8000
- **商品服务**: http://localhost:8001
- **订单服务**: http://localhost:8002
- **用户服务**: http://localhost:8003
- **GaussDB**: localhost:5432

## 本地开发部署

### 前端开发

```bash
cd frontend
npm install
npm run serve
```

前端将运行在 http://localhost:8080

### 后端开发

```bash
# 安装 .NET 6 SDK

# 启动各服务（需要先启动 GaussDB）
cd backend/GatewayService
dotnet run

cd backend/ProductService
dotnet run

cd backend/OrderService
dotnet run

cd backend/UserService
dotnet run
```

## 生产环境部署

### 1. 修改配置

编辑 `docker-compose.yml`，修改以下配置：

- 数据库密码
- JWT密钥
- 端口映射
- 资源限制

### 2. 使用环境变量

创建 `.env` 文件：

```env
GAUSSDB_PASSWORD=your_secure_password
JWT_SECRET=your_jwt_secret_key
```

修改 `docker-compose.yml` 引用环境变量。

### 3. 数据持久化

确保 `volumes` 配置正确，数据存储在 Docker 卷中：

```yaml
volumes:
  gaussdb-data:
    driver: local
```

### 4. 健康检查

添加健康检查配置：

```yaml
healthcheck:
  test: ["CMD", "curl", "-f", "http://localhost:80/health"]
  interval: 30s
  timeout: 10s
  retries: 3
```

### 5. 日志管理

配置日志驱动和限制：

```yaml
logging:
  driver: "json-file"
  options:
    max-size: "10m"
    max-file: "3"
```

## 监控和维护

### 查看日志

```bash
# 查看所有服务日志
docker-compose logs

# 查看特定服务日志
docker-compose logs -f product-service

# 查看最近100行日志
docker-compose logs --tail=100
```

### 进入容器

```bash
# 进入 GaussDB
docker-compose exec gaussdb bash

# 进入商品服务
docker-compose exec product-service sh
```

### 备份数据

```bash
# 备份 GaussDB 数据
docker-compose exec gaussdb sh -c 'pg_dumpall -U postgres > /backup/backup.sql'

# 从备份恢复
docker-compose exec -T gaussdb sh -c 'psql -U postgres' < backup.sql
```

### 更新部署

```bash
# 拉取最新代码
git pull

# 重新构建并启动
docker-compose up -d --build

# 清理旧镜像
docker image prune -f
```

## 故障排查

### 服务启动失败

1. 检查端口是否被占用
2. 检查日志: `docker-compose logs <service-name>`
3. 确保数据库已启动

### 数据库连接失败

1. 检查 GaussDB 是否正常运行
2. 验证连接字符串配置
3. 检查网络连通性

### 前端无法访问后端

1. 检查 API网关配置
2. 确认 CORS 配置正确
3. 查看浏览器控制台错误信息

## 性能优化

1. **数据库优化**: 调整 GaussDB 内存配置
2. **缓存策略**: 启用 Redis 缓存
3. **负载均衡**: 多实例部署微服务
4. **CDN加速**: 前端静态资源使用 CDN

## 安全建议

1. 修改默认密码和密钥
2. 启用 HTTPS
3. 配置防火墙规则
4. 定期更新依赖包
5. 启用审计日志
