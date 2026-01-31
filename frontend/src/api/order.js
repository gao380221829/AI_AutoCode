import request from '@/utils/request'

export function createOrder(data) {
  return request.post('/orders', data)
}

export function getOrders() {
  return request.get('/orders')
}

export function getOrder(id) {
  return request.get(`/orders/${id}`)
}

export function updateOrderStatus(id, status) {
  return request.put(`/orders/${id}/status`, { status })
}
