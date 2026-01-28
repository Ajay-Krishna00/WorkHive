import { jobsApi } from '../../services/api'

const state = {
  jobs: [],
  availableTypes: [],
  currentJob: null,
  searchTerm: '',
  selectedType: '',
  selectedDateRange: '',
  loading: false,
  error: null,
  successMessage: null
}

const getters = {
  jobs: (state) => state.jobs,
  availableTypes: (state) => state.availableTypes,
  currentJob: (state) => state.currentJob,
  searchTerm: (state) => state.searchTerm,
  selectedType: (state) => state.selectedType,
  selectedDateRange: (state) => state.selectedDateRange,
  loading: (state) => state.loading,
  error: (state) => state.error,
  successMessage: (state) => state.successMessage
}

const actions = {
  async fetchJobs({ commit }, { search, jobType, dateRange } = {}) {
    commit('SET_LOADING', true)
    commit('SET_ERROR', null)
    try {
      const response = await jobsApi.getJobs({ search, jobType, dateRange })
      const data = response.data
      
      commit('SET_JOBS', data.jobs)
      commit('SET_AVAILABLE_TYPES', data.availableTypes)
      commit('SET_SEARCH_TERM', data.searchTerm || '')
      commit('SET_SELECTED_TYPE', data.selectedType || '')
      commit('SET_SELECTED_DATE_RANGE', data.selectedDateRange || '')
      
      return { success: true }
    } catch (error) {
      const message = error.response?.data?.message || 'Failed to fetch jobs'
      commit('SET_ERROR', message)
      return { success: false, message }
    } finally {
      commit('SET_LOADING', false)
    }
  },

  async fetchAllJobs({ commit }) {
    commit('SET_LOADING', true)
    commit('SET_ERROR', null)
    try {
      const response = await jobsApi.getAllJobs()
      commit('SET_JOBS', response.data)
      return { success: true }
    } catch (error) {
      const message = error.response?.data?.message || 'Failed to fetch jobs'
      commit('SET_ERROR', message)
      return { success: false, message }
    } finally {
      commit('SET_LOADING', false)
    }
  },

  async fetchJob({ commit }, id) {
    commit('SET_LOADING', true)
    commit('SET_ERROR', null)
    try {
      const response = await jobsApi.getJob(id)
      commit('SET_CURRENT_JOB', response.data)
      return { success: true, job: response.data }
    } catch (error) {
      const message = error.response?.data?.message || 'Failed to fetch job'
      commit('SET_ERROR', message)
      return { success: false, message }
    } finally {
      commit('SET_LOADING', false)
    }
  },

  async createJob({ commit }, jobData) {
    commit('SET_LOADING', true)
    commit('SET_ERROR', null)
    try {
      const response = await jobsApi.createJob(jobData)
      commit('SET_SUCCESS_MESSAGE', 'Job created successfully')
      return { success: true, job: response.data }
    } catch (error) {
      const message = error.response?.data?.message || 'Failed to create job'
      commit('SET_ERROR', message)
      return { success: false, message }
    } finally {
      commit('SET_LOADING', false)
    }
  },

  async updateJob({ commit }, { id, data }) {
    commit('SET_LOADING', true)
    commit('SET_ERROR', null)
    try {
      const response = await jobsApi.updateJob(id, data)
      commit('SET_SUCCESS_MESSAGE', 'Job updated successfully')
      return { success: true, job: response.data }
    } catch (error) {
      const message = error.response?.data?.message || 'Failed to update job'
      commit('SET_ERROR', message)
      return { success: false, message }
    } finally {
      commit('SET_LOADING', false)
    }
  },

  async deleteJob({ commit }, id) {
    commit('SET_LOADING', true)
    commit('SET_ERROR', null)
    try {
      await jobsApi.deleteJob(id)
      commit('SET_SUCCESS_MESSAGE', 'Job deleted successfully')
      return { success: true }
    } catch (error) {
      const message = error.response?.data?.message || 'Failed to delete job'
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
  SET_JOBS(state, jobs) {
    state.jobs = jobs
  },
  SET_AVAILABLE_TYPES(state, types) {
    state.availableTypes = types
  },
  SET_CURRENT_JOB(state, job) {
    state.currentJob = job
  },
  SET_SEARCH_TERM(state, term) {
    state.searchTerm = term
  },
  SET_SELECTED_TYPE(state, type) {
    state.selectedType = type
  },
  SET_SELECTED_DATE_RANGE(state, range) {
    state.selectedDateRange = range
  },
  SET_LOADING(state, loading) {
    state.loading = loading
  },
  SET_ERROR(state, error) {
    state.error = error
  },
  SET_SUCCESS_MESSAGE(state, message) {
    state.successMessage = message
  },
  UPDATE_JOB_SAVED_STATUS(state, { jobId, isSaved }) {
    const job = state.jobs.find(j => j.id === jobId)
    if (job) {
      job.isSaved = isSaved
    }
  }
}

export default {
  namespaced: true,
  state,
  getters,
  actions,
  mutations
}
