<template>
  <div class="cart">
    <h2>购物车</h2>

    <el-empty v-if="cartItems.length === 0" description="购物车为空"></el-empty>

    <div v-else class="cart-content">
      <el-table :data="cartItems" style="width: 100%">
        <el-table-column label="商品" width="300">
          <template slot-scope="scope">
            <div class="product-cell">
              <div class="product-thumb" :style="{ backgroundImage: `url(${scope.row.image})` }"></div>
              <span>{{ scope.row.name }}</span>
            </div>
          </template>
        </el-table-column>
        <el-table-column label="价格" width="120">
          <template slot-scope="scope">
            <span class="price">¥{{ scope.row.price }}</span>
          </template>
        </el-table-column>
        <el-table-column label="数量" width="150">
          <template slot-scope="scope">
            <el-input-number
              v-model="scope.row.quantity"
              :min="1"
              :max="99"
              size="small"
              @change="updateQuantity(scope.row)"
            ></el-input-number>
          </template>
        </el-table-column>
        <el-table-column label="小计" width="120">
          <template slot-scope="scope">
            <span class="price">¥{{ (scope.row.price * scope.row.quantity).toFixed(2) }}</span>
          </template>
        </el-table-column>
        <el-table-column label="操作">
          <template slot-scope="scope">
            <el-button type="danger" icon="el-icon-delete" size="small" @click="removeFromCart(scope.row.id)">
              删除
            </el-button>
          </template>
        </el-table-column>
      </el-table>

      <div class="cart-footer">
        <div class="cart-total">
          <span>总计：</span>
          <span class="total-price">¥{{ cartTotalPrice.toFixed(2) }}</span>
        </div>
        <div class="cart-actions">
          <el-button @click="$router.push('/products')">继续购物</el-button>
          <el-button type="primary" @click="checkout">结算</el-button>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  name: 'Cart',
  computed: {
    cartItems() {
      return this.$store.state.cart
    },
    cartTotalPrice() {
      return this.$store.getters.cartTotalPrice
    }
  },
  methods: {
    updateQuantity(item) {
      this.$store.dispatch('updateCartQuantity', {
        productId: item.id,
        quantity: item.quantity
      })
    },
    removeFromCart(productId) {
      this.$store.dispatch('removeFromCart', productId)
      this.$message.success('已从购物车移除')
    },
    checkout() {
      if (!this.$store.getters.isLoggedIn) {
        this.$message.warning('请先登录')
        this.$router.push('/login')
        return
      }
      this.$router.push('/orders')
    }
  }
}
</script>

<style scoped>
.cart {
  padding: 20px 0;
}

.cart h2 {
  margin-bottom: 30px;
  color: #303133;
}

.product-cell {
  display: flex;
  align-items: center;
}

.product-thumb {
  width: 50px;
  height: 50px;
  background-size: cover;
  background-position: center;
  margin-right: 12px;
  border-radius: 4px;
}

.price {
  color: #F56C6C;
  font-weight: bold;
}

.cart-footer {
  margin-top: 30px;
  padding: 20px;
  background-color: #f5f7fa;
  border-radius: 4px;
}

.cart-total {
  text-align: right;
  margin-bottom: 20px;
}

.cart-total span {
  font-size: 18px;
}

.total-price {
  color: #F56C6C;
  font-size: 28px;
  font-weight: bold;
  margin-left: 10px;
}

.cart-actions {
  text-align: right;
}
</style>
