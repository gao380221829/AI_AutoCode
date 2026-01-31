-- 用户数据库初始化脚本

CREATE TABLE IF NOT EXISTS Users (
    Id SERIAL PRIMARY KEY,
    Username VARCHAR(50) UNIQUE NOT NULL,
    Email VARCHAR(100) UNIQUE NOT NULL,
    Password VARCHAR(255) NOT NULL,
    Phone VARCHAR(20),
    Address TEXT,
    CreatedAt TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TIMESTAMP
);

-- 插入测试用户 (密码: password123)
INSERT INTO Users (Username, Email, Password, Phone, Address) VALUES
('admin', 'admin@ecommerce.com', 'VGVzdFNhbHQ=:dG9UeGxWYk54V3pMZk9Qb0ZQbUZ5M0tjMVRuN05oTlQ=', '13800138000', '北京市朝阳区建国路88号'),
('user1', 'user1@test.com', 'VGVzdFNhbHQ=:dG9UeGxWYk54V3pMZk9Qb0ZQbUZ5M0tjMVRuN05oTlQ=', '13900139000', '上海市浦东新区世纪大道100号'),
('user2', 'user2@test.com', 'VGVzdFNhbHQ=:dG9UeGxWYk54V3pMZk9Qb0ZQbUZ5M0tjMVRuN05oTlQ=', '13700137000', '广州市天河区珠江新城');

-- 创建索引
CREATE INDEX idx_users_username ON Users(Username);
CREATE INDEX idx_users_email ON Users(Email);
CREATE INDEX idx_users_createdat ON Users(CreatedAt);
