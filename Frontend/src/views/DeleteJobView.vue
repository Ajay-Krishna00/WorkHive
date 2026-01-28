<template>
  <div>
    <h2 class="mt-4">Delete job</h2>

    <AlertMessage 
      :show="!!error" 
      :message="error" 
      type="danger" 
      @close="clearMessages"
    />

    <div v-if="loading && !currentJob" class="text-center py-5">
      <div class="spinner-border" role="status">
        <span class="visually-hidden">Loading...</span>
      </div>
    </div>

    <div v-else-if="currentJob" class="card mt-4">
      <div class="card-body">
        <h3 class="text-danger">Are you sure you want to delete this job?</h3>
        
        <dl class="row mt-4">
          <dt class="col-sm-3">Title</dt>
          <dd class="col-sm-9">{{ currentJob.title }}</dd>

          <dt class="col-sm-3">Company</dt>
          <dd class="col-sm-9">{{ currentJob.companyName || '-' }}</dd>

          <dt class="col-sm-3">Location</dt>
          <dd class="col-sm-9">{{ currentJob.location || '-' }}</dd>

          <dt class="col-sm-3">Type</dt>
          <dd class="col-sm-9">{{ currentJob.type || '-' }}</dd>

          <dt class="col-sm-3">Posted</dt>
          <dd class="col-sm-9">{{ formatDate(currentJob.postedDate) }}</dd>

          <dt class="col-sm-3">Status</dt>
          <dd class="col-sm-9">
            <span v-if="currentJob.isActive" class="badge bg-success">Active</span>
            <span v-else class="badge bg-secondary">Inactive</span>
          </dd>
        </dl>

        <div class="d-flex gap-2 mt-4">
          <button 
            @click="handleDelete" 
            class="btn btn-danger" 
            :disabled="loading"
          >
            <span v-if="loading" class="spinner-border spinner-border-sm me-2" role="status"></span>
            Delete
          </button>
          <router-link to="/jobs/manage" class="btn btn-outline-secondary">Cancel</router-link>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { mapGetters, mapActions } from 'vuex'
import AlertMessage from '../components/AlertMessage.vue'

export default {
  name: 'DeleteJobView',
  components: {
    AlertMessage
  },
  computed: {
    ...mapGetters('jobs', ['currentJob', 'loading', 'error'])
  },
  methods: {
    ...mapActions('jobs', ['fetchJob', 'deleteJob', 'clearMessages']),
    formatDate(date) {
      if (!date) return '-'
      return new Date(date).toLocaleDateString('en-US', { 
        month: 'short', 
        day: '2-digit', 
        year: 'numeric' 
      })
    },
    async handleDelete() {
      const result = await this.deleteJob(this.$route.params.id)
      if (result.success) {
        this.$router.push('/jobs/manage')
      }
    }
  },
  mounted() {
    this.fetchJob(this.$route.params.id)
  }
}
</script>
