<template>
  <div class="my-4">
    <AlertMessage 
      :show="!!successMessage" 
      :message="successMessage" 
      type="success" 
      @close="clearMessages"
    />
    <AlertMessage 
      :show="!!errorMessage" 
      :message="errorMessage" 
      type="danger" 
      @close="clearMessages"
    />

    <section id="jobs">
      <div class="d-flex flex-column flex-md-row justify-content-between align-items-md-end mb-4">
        <div>
          <h2 class="text-primary mb-1">Latest Internships &amp; Jobs</h2>
          <p class="text-muted mb-0">Curated opportunities from trusted sources.</p>
        </div>
      </div>

      <form @submit.prevent="handleSearch" class="row g-3 align-items-end mb-4">
        <div class="col-lg-6">
          <label for="search" class="form-label">Search</label>
          <input 
            v-model="searchTerm" 
            type="text" 
            id="search" 
            class="form-control"
            placeholder="Search by title, company, or keywords"
          />
        </div>
        <div class="col-md-3">
          <label for="jobType" class="form-label">Type</label>
          <select v-model="selectedType" id="jobType" class="form-select">
            <option value="">All types</option>
            <option v-for="type in availableTypes" :key="type" :value="type">{{ type }}</option>
          </select>
        </div>
        <div class="col-md-3">
          <label for="dateRange" class="form-label">Posted within</label>
          <select v-model="selectedDateRange" id="dateRange" class="form-select">
            <option value="">Any time</option>
            <option value="last7">Last 7 days</option>
            <option value="last30">Last 30 days</option>
            <option value="last90">Last 90 days</option>
            <option value="last365">Past year</option>
          </select>
        </div>
        <div class="col-12 d-flex gap-2">
          <button type="submit" class="btn btn-primary">Search</button>
          <button type="button" @click="handleReset" class="btn btn-outline-secondary">Reset</button>
        </div>
      </form>

      <div v-if="loading" class="text-center py-5">
        <div class="spinner-border" role="status">
          <span class="visually-hidden">Loading...</span>
        </div>
      </div>

      <div v-else-if="jobs.length === 0" class="alert alert-info">
        New opportunities coming soon. Check back later!
      </div>

      <div v-else class="row row-cols-1 row-cols-md-2 row-cols-xl-3 g-4">
        <div v-for="job in jobs" :key="job.id" class="col">
          <JobCard :job="job" />
        </div>
      </div>
    </section>
  </div>
</template>

<script>
import { mapGetters, mapActions } from 'vuex'
import JobCard from '../components/JobCard.vue'
import AlertMessage from '../components/AlertMessage.vue'

export default {
  name: 'HomeView',
  components: {
    JobCard,
    AlertMessage
  },
  data() {
    return {
      searchTerm: '',
      selectedType: '',
      selectedDateRange: ''
    }
  },
  computed: {
    ...mapGetters('jobs', ['jobs', 'availableTypes', 'loading', 'error', 'successMessage']),
    ...mapGetters('bookmarks', { bookmarkSuccess: 'successMessage', bookmarkError: 'error' }),
    errorMessage() {
      return this.error || this.bookmarkError
    },
    successMessageComputed() {
      return this.successMessage || this.bookmarkSuccess
    }
  },
  methods: {
    ...mapActions('jobs', ['fetchJobs', 'clearMessages']),
    ...mapActions('bookmarks', { clearBookmarkMessages: 'clearMessages' }),
    handleSearch() {
      this.fetchJobs({
        search: this.searchTerm,
        jobType: this.selectedType,
        dateRange: this.selectedDateRange
      })
    },
    handleReset() {
      this.searchTerm = ''
      this.selectedType = ''
      this.selectedDateRange = ''
      this.fetchJobs({})
    }
  },
  mounted() {
    this.fetchJobs({})
  }
}
</script>
