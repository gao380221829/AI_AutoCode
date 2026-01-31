<template>
  <div class="products">
    <div class="filter-bar">
      <el-input v-model="searchQuery" placeholder="搜索商品" prefix-icon="el-icon-search" clearable @clear="loadProducts" @keyup.enter.native="loadProducts">
        <el-button slot="append" icon="el-icon-search" @click="loadProducts"></el-button>
      </el-input>
    </div>

    <el-row :gutter="20">
      <el-col :xs="24" :sm="12" :md="8" :lg="6" v-for="product in products" :key="product.id">
        <el-card :body-style="{ padding: '0px' }" class="product-card">
          <div class="product-image" :style="{ backgroundImage: `url(${product.image})` }"></div>
          <div class="product-info">
            <h3>{{ product.name }}</h3>
            <p class="product-description">{{ product.description }}</p>
            <div class="product-footer">
              <span class="price">¥{{ product.price }}</span>
              <el-button type="primary" size="small" @click="addToCart(product)">
                <i class="el-icon-shopping-cart-2"></i> 加入购物车
              </el-button>
            </div>
          </div>
        </el-card>
      </el-col>
    </el-row>

    <div v-if="loading" class="loading">
      <el-loading :loading="true"></el-loading>
    </div>
  </div>
</template>

<script>
import { getProducts } from '@/api/product'

export default {
  name: 'Products',
  data() {
    return {
      products: [],
      searchQuery: '',
      loading: false
    }
  },
  mounted() {
    this.loadProducts()
  },
  methods: {
    async loadProducts() {
      this.loading = true
      try {
        const response = await getProducts()
        this.products = this.searchQuery
          ? response.data.filter(p => p.name.includes(this.searchQuery))
          : response.data
        this.$store.commit('SET_PRODUCTS', this.products)
      } catch (error) {
        this.$message.error('加载商品失败')
        console.error(error)
      } finally {
        this.loading = false
      }
    },
    addToCart(product) {
      this.$store.dispatch('addToCart', product)
      this.$message.success('已添加到购物车')
    }
  }
}
</script>

<style scoped>
.products {
  padding: 20px 0;
}

.filter-bar {
  margin-bottom: 30px;
}

.product-card {
  margin-bottom: 20px;
  transition: transform 0.3s;
}

.product-card:hover {
  transform: translateY(-5px);
  box-shadow: 0 8px 16px rgba(0, 0, 0, 0.15);
}

.product-image {
  height: 200px;
  background-size: cover;
  background-position: center;
}

.product-info {
  padding: 16px;
}

.product-info h3 {
  font-size: 18px;
  margin-bottom: 8px;
  color: #303133;
}

.product-description {
  color: #909399;
  font-size: 14px;
  margin-bottom: 12px;
  height: 40px;
  overflow: hidden;
  text-overflow: ellipsis;
  display: -webkit-box;
  -webkit-line-clamp: 2;
  -webkit-box-orient: vertical;
}

.product-footer {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.price {
  color: #F56C6C;
  font-size: 20px;
  font-weight: bold;
}

.loading {
  text-align: center;
  padding: 40px;
}
</style>
