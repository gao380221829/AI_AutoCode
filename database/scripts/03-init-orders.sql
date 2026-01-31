-- 订单数据库初始化脚本

CREATE TABLE IF NOT EXISTS Orders (
    Id SERIAL PRIMARY KEY,
    OrderNumber VARCHAR(50) UNIQUE NOT NULL,
    UserId INTEGER NOT NULL,
    Status VARCHAR(20) NOT NULL DEFAULT 'pending',
    TotalAmount DECIMAL(10, 2) NOT NULL,
    CreatedAt TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TIMESTAMP
);

CREATE TABLE IF NOT EXISTS OrderItems (
    Id SERIAL PRIMARY KEY,
    OrderId INTEGER NOT NULL,
    ProductId INTEGER NOT NULL,
    ProductName VARCHAR(255) NOT NULL,
    ProductImage VARCHAR(500),
    Price DECIMAL(10, 2) NOT NULL,
    Quantity INTEGER NOT NULL,
    FOREIGN KEY (OrderId) REFERENCES Orders(Id) ON DELETE CASCADE
);

-- 创建索引
CREATE INDEX idx_orders_userid ON Orders(UserId);
CREATE INDEX idx_orders_status ON Orders(Status);
CREATE INDEX idx_orders_ordernumber ON Orders(OrderNumber);
CREATE INDEX idx_orders_createdat ON Orders(CreatedAt);
CREATE INDEX idx_orderitems_orderid ON OrderItems(OrderId);
CREATE INDEX idx_orderitems_productid ON OrderItems(ProductId);
