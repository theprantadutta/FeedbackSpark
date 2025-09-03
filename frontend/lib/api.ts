import axios from 'axios'

const API_URL = process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5000'

export const api = axios.create({
  baseURL: `${API_URL}/api`,
  headers: {
    'Content-Type': 'application/json',
  },
})

// Request interceptor to add auth token
api.interceptors.request.use((config) => {
  const token = localStorage.getItem('token')
  if (token) {
    config.headers.Authorization = `Bearer ${token}`
  }
  return config
})

// Response interceptor to handle auth errors
api.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401) {
      localStorage.removeItem('token')
      localStorage.removeItem('user')
      window.location.href = '/auth/login'
    }
    return Promise.reject(error)
  }
)

// Auth API
export const authApi = {
  register: (data: { email: string; password: string }) =>
    api.post('/auth/register', data),
  
  login: (data: { email: string; password: string }) =>
    api.post('/auth/login', data),
  
  forgotPassword: (data: { email: string }) =>
    api.post('/auth/forgot-password', data),
  
  resetPassword: (data: { token: string; newPassword: string }) =>
    api.post('/auth/reset-password', data),
}

// Forms API
export const formsApi = {
  create: (data: any) => api.post('/forms', data),
  getAll: () => api.get('/forms'),
  getById: (id: string) => api.get(`/forms/${id}`),
  update: (id: string, data: any) => api.put(`/forms/${id}`, data),
  delete: (id: string) => api.delete(`/forms/${id}`),
  getPublic: (publicId: string) => api.get(`/forms/p/${publicId}`),
}

// Feedback API
export const feedbackApi = {
  submit: (publicId: string, data: any) =>
    api.post(`/feedback/submit/${publicId}`, data),
  
  getFormFeedback: (formId: string, params?: any) =>
    api.get(`/feedback/forms/${formId}`, { params }),
  
  delete: (feedbackId: string) =>
    api.delete(`/feedback/${feedbackId}`),
}
