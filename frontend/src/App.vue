<template>
  <div id="app">
    <el-container>
      <el-header>
        <div class="header-content">
          <h1>电商平台</h1>
          <div class="nav-menu">
            <el-menu mode="horizontal" :default-active="activeMenu" @select="handleSelect">
              <el-menu-item index="/">首页</el-menu-item>
              <el-menu-item index="/products">商品</el-menu-item>
              <el-menu-item index="/cart">购物车</el-menu-item>
              <el-menu-item index="/orders">订单</el-menu-item>
            </el-menu>
          </div>
          <div class="user-actions">
            <el-button v-if="!isLoggedIn" type="primary" @click="$router.push('/login')">登录</el-button>
            <el-dropdown v-else @command="handleCommand">
              <span class="el-dropdown-link">
                {{ userInfo.username }} <i class="el-icon-arrow-down el-icon--right"></i>
              </span>
              <el-dropdown-menu slot="dropdown">
                <el-dropdown-item command="logout">退出登录</el-dropdown-item>
              </el-dropdown-menu>
            </el-dropdown>
          </div>
        </div>
      </el-header>
      <el-main>
        <router-view />
      </el-main>
    </el-container>
  </div>
</template>

<script>
export default {
  name: 'App',
  computed: {
    isLoggedIn() {
      return this.$store.getters.isLoggedIn
    },
    userInfo() {
      return this.$store.getters.userInfo || {}
    },
    activeMenu() {
      return this.$route.path
    }
  },
  methods: {
    handleSelect(index) {
      this.$router.push(index)
    },
    handleCommand(command) {
      if (command === 'logout') {
        this.$store.dispatch('logout')
        this.$router.push('/login')
      }
    }
  }
}
</script>

<style>
* {
  margin: 0;
  padding: 0;
  box-sizing: border-box;
}

#app {
  font-family: 'Avenir', Helvetica, Arial, sans-serif;
  -webkit-font-smoothing: antialiased;
  -moz-osx-font-smoothing: grayscale;
}

.el-header {
  background-color: #409EFF;
  color: white;
  padding: 0;
  box-shadow: 0 2px 12px 0 rgba(0, 0, 0, 0.1);
}

.header-content {
  display: flex;
  align-items: center;
  justify-content: space-between;
  max-width: 1200px;
  margin: 0 auto;
  padding: 0 20px;
}

.header-content h1 {
  font-size: 24px;
  margin-right: 40px;
}

.el-menu {
  background-color: transparent;
  border-bottom: none;
}

.el-menu--horizontal > .el-menu-item {
  color: white;
}

.el-menu--horizontal > .el-menu-item:hover,
.el-menu--horizontal > .el-menu-item.is-active {
  background-color: rgba(255, 255, 255, 0.1);
  color: white;
}

.el-dropdown-link {
  cursor: pointer;
  color: white;
}

.el-main {
  max-width: 1200px;
  margin: 0 auto;
  padding: 20px;
}
</style>
