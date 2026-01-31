-- 商品数据库初始化脚本

CREATE TABLE IF NOT EXISTS Products (
    Id SERIAL PRIMARY KEY,
    Name VARCHAR(255) NOT NULL,
    Description TEXT,
    Price DECIMAL(10, 2) NOT NULL,
    Stock INTEGER NOT NULL DEFAULT 0,
    Image VARCHAR(500),
    Category VARCHAR(100),
    IsActive BOOLEAN DEFAULT true,
    CreatedAt TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TIMESTAMP
);

-- 插入示例商品数据
INSERT INTO Products (Name, Description, Price, Stock, Image, Category) VALUES
('智能手机 X', '最新款智能手机，配备高性能处理器和超清摄像头', 4999.00, 100, 'https://via.placeholder.com/300x300/409EFF/ffffff?text=Phone', '电子产品'),
('笔记本电脑 Pro', '轻薄设计，强大性能，适合办公和娱乐', 7999.00, 50, 'https://via.placeholder.com/300x300/67C23A/ffffff?text=Laptop', '电子产品'),
('无线蓝牙耳机', '降噪功能，长续航，音质出众', 299.00, 200, 'https://via.placeholder.com/300x300/E6A23C/ffffff?text=Headphone', '电子产品'),
('智能手表', '健康监测，运动追踪，防水设计', 1299.00, 80, 'https://via.placeholder.com/300x300/F56C6C/ffffff?text=Watch', '电子产品'),
('4K高清显示器', '超清画质，护眼模式，多接口支持', 2499.00, 60, 'https://via.placeholder.com/300x300/909399/ffffff?text=Monitor', '电子产品'),
('机械键盘', 'RGB背光，青轴手感，电竞级体验', 599.00, 150, 'https://via.placeholder.com/300x300/303133/ffffff?text=Keyboard', '电脑配件'),
('游戏鼠标', '高精度光学传感器，可编程按键', 399.00, 120, 'https://via.placeholder.com/300x300/606266/ffffff?text=Mouse', '电脑配件'),
('USB-C数据线', '快充传输，坚固耐用，多设备兼容', 49.00, 500, 'https://via.placeholder.com/300x300/409EFF/ffffff?text=Cable', '配件'),
('移动电源 20000mAh', '大容量，快充输出，便携设计', 199.00, 200, 'https://via.placeholder.com/300x300/67C23A/ffffff?text=Powerbank', '配件'),
('平板电脑 Air', '轻薄便携，高清屏幕，适合学习娱乐', 3599.00, 70, 'https://via.placeholder.com/300x300/E6A23C/ffffff?text=Tablet', '电子产品');

-- 创建索引
CREATE INDEX idx_products_category ON Products(Category);
CREATE INDEX idx_products_isactive ON Products(IsActive);
CREATE INDEX idx_products_createdat ON Products(CreatedAt);
