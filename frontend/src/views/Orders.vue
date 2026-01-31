<template>
  <div class="orders">
    <div class="orders-header">
      <h2>我的订单</h2>
    </div>

    <el-empty v-if="orders.length === 0" description="暂无订单"></el-empty>

    <div v-else class="orders-list">
      <el-card v-for="order in orders" :key="order.id" class="order-card">
        <div class="order-header">
          <span class="order-id">订单号：{{ order.orderNumber }}</span>
          <el-tag :type="getStatusType(order.status)">{{ getStatusText(order.status) }}</el-tag>
        </div>

        <div class="order-items">
          <div v-for="item in order.items" :key="item.id" class="order-item">
            <div class="item-image" :style="{ backgroundImage: `url(${item.image})` }"></div>
            <div class="item-info">
              <h4>{{ item.name }}</h4>
              <p>数量：{{ item.quantity }}</p>
            </div>
            <div class="item-price">¥{{ (item.price * item.quantity).toFixed(2) }}</div>
          </div>
        </div>

        <div class="order-footer">
          <span class="order-total">订单总额：¥{{ order.totalAmount.toFixed(2) }}</span>
          <span class="order-time">创建时间：{{ formatDate(order.createdAt) }}</span>
        </div>
      </el-card>
    </div>

    <el-dialog title="确认订单" :visible.sync="checkoutDialogVisible" width="600px">
      <div class="checkout-summary">
        <h3>订单商品</h3>
        <div v-for="item in cartItems" :key="item.id" class="checkout-item">
          <span>{{ item.name }} × {{ item.quantity }}</span>
          <span>¥{{ (item.price * item.quantity).toFixed(2) }}</span>
        </div>
        <div class="checkout-total">
          <strong>总计：¥{{ cartTotalPrice.toFixed(2) }}</strong>
        </div>
      </div>
      <span slot="footer" class="dialog-footer">
        <el-button @click="checkoutDialogVisible = false">取消</el-button>
        <el-button type="primary" @click="confirmOrder" :loading="submitting">确认下单</el-button>
      </span>
    </el-dialog>

    <el-button v-if="cartItems.length > 0" type="primary" class="checkout-btn" @click="showCheckoutDialog">
      立即结算 (¥{{ cartTotalPrice.toFixed(2) }})
    </el-button>
  </div>
</template>

<script>
import { getOrders, createOrder } from '@/api/order'

export default {
  name: 'Orders',
  data() {
    return {
      orders: [],
      checkoutDialogVisible: false,
      submitting: false
    }
  },
  computed: {
    cartItems() {
      return this.$store.state.cart
    },
    cartTotalPrice() {
      return this.$store.getters.cartTotalPrice
    }
  },
  mounted() {
    if (this.$store.getters.isLoggedIn) {
      this.loadOrders()
    }
  },
  methods: {
    async loadOrders() {
      try {
        const response = await getOrders()
        this.orders = response.data
      } catch (error) {
        this.$message.error('加载订单失败')
        console.error(error)
      }
    },
    showCheckoutDialog() {
      this.checkoutDialogVisible = true
    },
    async confirmOrder() {
      this.submitting = true
      try {
        const orderData = {
          items: this.cartItems.map(item => ({
            productId: item.id,
            productName: item.name,
            productImage: item.image,
            price: item.price,
            quantity: item.quantity
          })),
          totalAmount: this.cartTotalPrice
        }

        await createOrder(orderData)
        this.$message.success('订单创建成功')
        this.$store.dispatch('clearCart')
        this.checkoutDialogVisible = false
        this.loadOrders()
      } catch (error) {
        this.$message.error('订单创建失败')
        console.error(error)
      } finally {
        this.submitting = false
      }
    },
    getStatusType(status) {
      const typeMap = {
        'pending': 'warning',
        'paid': 'primary',
        'shipped': 'info',
        'completed': 'success',
        'cancelled': 'danger'
      }
      return typeMap[status] || 'info'
    },
    getStatusText(status) {
      const textMap = {
        'pending': '待支付',
        'paid': '已支付',
        'shipped': '已发货',
        'completed': '已完成',
        'cancelled': '已取消'
      }
      return textMap[status] || status
    },
    formatDate(date) {
      return new Date(date).toLocaleString('zh-CN')
    }
  }
}
</script>

<style scoped>
.orders {
  padding: 20px 0;
  position: relative;
}

.orders-header h2 {
  margin-bottom: 30px;
  color: #303133;
}

.order-card {
  margin-bottom: 20px;
}

.order-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding-bottom: 15px;
  border-bottom: 1px solid #ebeef5;
  margin-bottom: 15px;
}

.order-id {
  font-weight: bold;
  color: #606266;
}

.order-items {
  margin-bottom: 15px;
}

.order-item {
  display: flex;
  align-items: center;
  padding: 10px 0;
}

.item-image {
  width: 60px;
  height: 60px;
  background-size: cover;
  background-position: center;
  margin-right: 15px;
  border-radius: 4px;
}

.item-info {
  flex: 1;
}

.item-info h4 {
  margin: 0 0 5px 0;
  font-size: 14px;
  color: #303133;
}

.item-info p {
  margin: 0;
  font-size: 12px;
  color: #909399;
}

.item-price {
  font-weight: bold;
  color: #F56C6C;
}

.order-footer {
  display: flex;
  justify-content: space-between;
  padding-top: 15px;
  border-top: 1px solid #ebeef5;
  color: #606266;
}

.order-total {
  font-weight: bold;
  color: #F56C6C;
}

.checkout-summary h3 {
  margin-bottom: 15px;
}

.checkout-item {
  display: flex;
  justify-content: space-between;
  padding: 10px 0;
  border-bottom: 1px solid #f0f0f0;
}

.checkout-total {
  text-align: right;
  margin-top: 20px;
  font-size: 18px;
  color: #F56C6C;
}

.checkout-btn {
  position: fixed;
  bottom: 40px;
  right: 40px;
  padding: 15px 30px;
  font-size: 16px;
  box-shadow: 0 4px 12px rgba(64, 158, 255, 0.4);
}
</style>
