<template>
  <div>
    <div class="d-flex justify-content-between align-items-center mt-4 mb-3">
      <h2 class="mb-0">Jobs</h2>
      <router-link to="/jobs/create" class="btn btn-primary">Create new job</router-link>
    </div>

    <AlertMessage 
      :show="!!successMessage" 
      :message="successMessage" 
      type="success" 
      @close="clearMessages"
    />
    <AlertMessage 
      :show="!!error" 
      :message="error" 
      type="danger" 
      @close="clearMessages"
    />

    <div v-if="loading" class="text-center py-5">
      <div class="spinner-border" role="status">
        <span class="visually-hidden">Loading...</span>
      </div>
    </div>

    <div v-else-if="jobs.length === 0" class="alert alert-info">
      No jobs have been posted yet.
    </div>

    <div v-else class="table-responsive">
      <table class="table table-striped align-middle">
        <thead>
          <tr>
            <th>Title</th>
            <th>Company</th>
            <th>Posted</th>
            <th>Status</th>
            <th></th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="job in jobs" :key="job.id">
            <td>{{ job.title }}</td>
            <td>{{ job.companyName }}</td>
            <td>{{ formatDate(job.postedDate) }}</td>
            <td>
              <span v-if="job.isActive" class="badge bg-success">Active</span>
              <span v-else class="badge bg-secondary">Inactive</span>
            </td>
            <td class="text-end">
              <router-link 
                :to="`/jobs/edit/${job.id}`" 
                class="btn btn-sm btn-outline-secondary"
              >
                Edit
              </router-link>
              <router-link 
                :to="`/jobs/delete/${job.id}`" 
                class="btn btn-sm btn-outline-danger ms-2"
              >
                Delete
              </router-link>
            </td>
          </tr>
        </tbody>
      </table>
    </div>
  </div>
</template>

<script>
import { mapGetters, mapActions } from 'vuex'
import AlertMessage from '../components/AlertMessage.vue'

export default {
  name: 'ManageJobsView',
  components: {
    AlertMessage
  },
  computed: {
    ...mapGetters('jobs', ['jobs', 'loading', 'error', 'successMessage'])
  },
  methods: {
    ...mapActions('jobs', ['fetchAllJobs', 'clearMessages']),
    formatDate(date) {
      if (!date) return '-'
      return new Date(date).toLocaleDateString('en-US', { 
        month: 'short', 
        day: '2-digit', 
        year: 'numeric' 
      })
    }
  },
  mounted() {
    this.fetchAllJobs()
  }
}
</script>
