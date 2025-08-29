<script setup>
import { ref, onMounted } from 'vue'
import axios from 'axios'

const categories = ref([])
const loading = ref(true)
const error = ref(null)

onMounted(async () => {
  try {
    const response = await axios.get('http://localhost:5001/api/category/all')
    categories.value = response.data
  } catch (err) {
    error.value = 'Lỗi khi lấy dữ liệu'
  } finally {
    loading.value = false
  }
})
</script>

<template>
  <div>
    <div v-if="loading">Đang tải...</div>
    <div v-else-if="error">{{ error }}</div>
    <ul v-else>
      <li v-for="cat in categories" :key="cat.id">{{ cat.name }}</li>
    </ul>
  </div>
  <div class="container">
    <div class="left">Bên trái</div>
    <div class="right">Bên phải</div>
  </div>
</template>

<style scoped>
  .container {
    display: flex;
    height: 100vh; /* full màn hình */
  }

  .left, .right {
    flex: 1; /* chia đều 50-50 */
    display: flex;
    align-items: center;
    justify-content: center;
    font-size: 24px;
  }

  .left {
    background-color: #f0f0f0;
    width: 25%;
  }

  .right {
    background-color: #d0d0d0;
    width: 75%;
  }
</style>
