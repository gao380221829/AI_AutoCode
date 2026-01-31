# 数据库初始化说明

本电商系统使用高斯DB (GaussDB) 数据库，支持PostgreSQL协议。

## 数据库结构

系统包含三个数据库：

1. **ecommerce_products** - 商品服务数据库
2. **ecommerce_users** - 用户服务数据库  
3. **ecommerce_orders** - 订单服务数据库

## 初始化脚本

数据库初始化脚本位于 `scripts/` 目录下：

- `01-init-products.sql` - 初始化商品数据库和示例数据
- `02-init-users.sql` - 初始化用户数据库和测试用户
- `03-init-orders.sql` - 初始化订单数据库表结构

## 手动初始化

如果使用 Docker Compose 部署，脚本会自动执行。

如果需要手动初始化：

```bash
# 连接到高斯DB
psql -h localhost -p 5432 -U postgres

# 创建数据库
CREATE DATABASE ecommerce_products;
CREATE DATABASE ecommerce_users;
CREATE DATABASE ecommerce_orders;

# 退出并分别执行脚本
\c ecommerce_products
\i scripts/01-init-products.sql

\c ecommerce_users
\i scripts/02-init-users.sql

\c ecommerce_orders
\i scripts/03-init-orders.sql
```

## 测试用户账号

系统预置以下测试用户（密码均为 `password123`）：

- **管理员**: admin / admin@ecommerce.com
- **用户1**: user1 / user1@test.com
- **用户2**: user2 / user2@test.com

## 高斯DB特性

高斯DB基于PostgreSQL开发，兼容PostgreSQL生态，主要特性包括：

- 高性能：基于列存和行存混合存储
- 高可用：支持主备复制和故障自动切换
- 安全性：支持数据加密、访问控制、审计日志
- 兼容性：完全兼容PostgreSQL协议和SQL语法
- 扩展性：支持水平扩展和分布式部署
