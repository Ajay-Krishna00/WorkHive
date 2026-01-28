import { bookmarksApi } from '../../services/api'

const state = {
  bookmarks: [],
  loading: false,
  error: null,
  successMessage: null
}

const getters = {
  bookmarks: (state) => state.bookmarks,
  loading: (state) => state.loading,
  error: (state) => state.error,
  successMessage: (state) => state.successMessage
}

const actions = {
  async fetchBookmarks({ commit }) {
    commit('SET_LOADING', true)
    commit('SET_ERROR', null)
    try {
      const response = await bookmarksApi.getBookmarks()
      commit('SET_BOOKMARKS', response.data)
      return { success: true }
    } catch (error) {
      const message = error.response?.data?.message || 'Failed to fetch bookmarks'
      commit('SET_ERROR', message)
      return { success: false, message }
    } finally {
      commit('SET_LOADING', false)
    }
  },

  async saveBookmark({ commit, dispatch }, jobId) {
    commit('SET_LOADING', true)
    commit('SET_ERROR', null)
    try {
      const response = await bookmarksApi.saveBookmark(jobId)
      commit('SET_SUCCESS_MESSAGE', response.data.message)
      // Update jobs list to reflect saved status
      commit('jobs/UPDATE_JOB_SAVED_STATUS', { jobId, isSaved: true }, { root: true })
      return { success: true, message: response.data.message }
    } catch (error) {
      const message = error.response?.data?.message || 'Failed to save job'
      commit('SET_ERROR', message)
      return { success: false, message }
    } finally {
      commit('SET_LOADING', false)
    }
  },

  async removeBookmark({ commit }, bookmarkId) {
    commit('SET_LOADING', true)
    commit('SET_ERROR', null)
    try {
      const response = await bookmarksApi.removeBookmark(bookmarkId)
      commit('REMOVE_BOOKMARK', bookmarkId)
      commit('SET_SUCCESS_MESSAGE', response.data.message)
      return { success: true, message: response.data.message }
    } catch (error) {
      const message = error.response?.data?.message || 'Failed to remove bookmark'
      commit('SET_ERROR', message)
      return { success: false, message }
    } finally {
      commit('SET_LOADING', false)
    }
  },

  clearMessages({ commit }) {
    commit('SET_ERROR', null)
    commit('SET_SUCCESS_MESSAGE', null)
  }
}

const mutations = {
  SET_BOOKMARKS(state, bookmarks) {
    state.bookmarks = bookmarks
  },
  REMOVE_BOOKMARK(state, bookmarkId) {
    state.bookmarks = state.bookmarks.filter(b => b.bookmarkId !== bookmarkId)
  },
  SET_LOADING(state, loading) {
    state.loading = loading
  },
  SET_ERROR(state, error) {
    state.error = error
  },
  SET_SUCCESS_MESSAGE(state, message) {
    state.successMessage = message
  }
}

export default {
  namespaced: true,
  state,
  getters,
  actions,
  mutations
}
