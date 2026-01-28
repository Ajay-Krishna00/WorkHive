import { authApi } from '../../services/api'

const state = {
  user: JSON.parse(localStorage.getItem('user')) || null,
  token: localStorage.getItem('token') || null,
  loading: false,
  error: null
}

const getters = {
  isAuthenticated: (state) => !!state.token,
  user: (state) => state.user,
  userRole: (state) => state.user?.role || null,
  userName: (state) => state.user?.name || null,
  isAdmin: (state) => state.user?.role === 'Admin',
  isUser: (state) => state.user?.role === 'User',
  loading: (state) => state.loading,
  error: (state) => state.error
}

const actions = {
  async login({ commit }, credentials) {
    commit('SET_LOADING', true)
    commit('SET_ERROR', null)
    try {
      const response = await authApi.login(credentials)
      const { token, user } = response.data
      
      localStorage.setItem('token', token)
      localStorage.setItem('user', JSON.stringify(user))
      
      commit('SET_TOKEN', token)
      commit('SET_USER', user)
      
      return { success: true }
    } catch (error) {
      const message = error.response?.data?.message || 'Login failed'
      commit('SET_ERROR', message)
      return { success: false, message }
    } finally {
      commit('SET_LOADING', false)
    }
  },

  async register({ commit }, data) {
    commit('SET_LOADING', true)
    commit('SET_ERROR', null)
    try {
      const response = await authApi.register(data)
      return { success: true, message: response.data.message }
    } catch (error) {
      const message = error.response?.data?.message || 'Registration failed'
      commit('SET_ERROR', message)
      return { success: false, message }
    } finally {
      commit('SET_LOADING', false)
    }
  },

  logout({ commit }) {
    localStorage.removeItem('token')
    localStorage.removeItem('user')
    commit('SET_TOKEN', null)
    commit('SET_USER', null)
  },

  clearError({ commit }) {
    commit('SET_ERROR', null)
  }
}

const mutations = {
  SET_USER(state, user) {
    state.user = user
  },
  SET_TOKEN(state, token) {
    state.token = token
  },
  SET_LOADING(state, loading) {
    state.loading = loading
  },
  SET_ERROR(state, error) {
    state.error = error
  }
}

export default {
  namespaced: true,
  state,
  getters,
  actions,
  mutations
}
