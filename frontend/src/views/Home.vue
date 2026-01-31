<template>
  <div class="home">
    <el-carousel height="400px" class="banner">
      <el-carousel-item v-for="(banner, index) in banners" :key="index">
        <div class="banner-item" :style="{ backgroundImage: `url(${banner.image})` }">
          <div class="banner-content">
            <h2>{{ banner.title }}</h2>
            <p>{{ banner.description }}</p>
          </div>
        </div>
      </el-carousel-item>
    </el-carousel>

    <div class="featured-products">
      <h2 class="section-title">精选商品</h2>
      <el-row :gutter="20">
        <el-col :xs="24" :sm="12" :md="8" :lg="6" v-for="product in featuredProducts" :key="product.id">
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
      <div class="view-more">
        <el-button type="primary" @click="$router.push('/products')">查看更多商品</el-button>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  name: 'Home',
  data() {
    return {
      banners: [
        { title: '新品上市', description: '精选好物，限时特惠', image: 'https://via.placeholder.com/1200x400/409EFF/ffffff?text=Banner+1' },
        { title: '超级优惠', description: '全场折扣，不容错过', image: 'https://via.placeholder.com/1200x400/67C23A/ffffff?text=Banner+2' },
        { title: '品质保证', description: '正品保障，放心购买', image: 'https://via.placeholder.com/1200x400/E6A23C/ffffff?text=Banner+3' }
      ],
      featuredProducts: []
    }
  },
  mounted() {
    this.loadFeaturedProducts()
  },
  methods: {
    async loadFeaturedProducts() {
      try {
        const response = await this.$store.dispatch('loadProducts')
        this.featuredProducts = response.slice(0, 4)
      } catch (error) {
        console.error('加载商品失败:', error)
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
.home {
  min-height: 100vh;
}

.banner-item {
  height: 100%;
  background-size: cover;
  background-position: center;
  display: flex;
  align-items: center;
  justify-content: center;
}

.banner-content {
  text-align: center;
  color: white;
  text-shadow: 0 2px 8px rgba(0, 0, 0, 0.5);
}

.banner-content h2 {
  font-size: 48px;
  margin-bottom: 16px;
}

.banner-content p {
  font-size: 24px;
}

.featured-products {
  margin-top: 40px;
}

.section-title {
  text-align: center;
  font-size: 32px;
  margin-bottom: 30px;
  color: #303133;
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
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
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

.view-more {
  text-align: center;
  margin-top: 30px;
}
</style>
