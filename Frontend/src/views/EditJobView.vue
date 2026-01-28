<template>
  <div>
    <h2 class="mt-4">Edit job</h2>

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

    <JobForm 
      v-else-if="currentJob"
      :initial-data="formData"
      :loading="loading"
      :errors="validationErrors"
      submit-text="Update"
      @submit="handleSubmit"
    />
  </div>
</template>

<script>
import { mapGetters, mapActions } from 'vuex'
import JobForm from '../components/JobForm.vue'
import AlertMessage from '../components/AlertMessage.vue'

export default {
  name: 'EditJobView',
  components: {
    JobForm,
    AlertMessage
  },
  data() {
    return {
      validationErrors: {}
    }
  },
  computed: {
    ...mapGetters('jobs', ['currentJob', 'loading', 'error']),
    formData() {
      if (!this.currentJob) return {}
      return {
        id: this.currentJob.id,
        title: this.currentJob.title || '',
        description: this.currentJob.description || '',
        location: this.currentJob.location || '',
        type: this.currentJob.type || '',
        duration: this.currentJob.duration || '',
        salaryRange: this.currentJob.salaryRange || '',
        applyUrl: this.currentJob.applyUrl || '',
        postedDate: this.currentJob.postedDate 
          ? new Date(this.currentJob.postedDate).toISOString().split('T')[0]
          : '',
        companyName: this.currentJob.companyName || '',
        sourceName: this.currentJob.sourceName || '',
        isActive: this.currentJob.isActive
      }
    }
  },
  methods: {
    ...mapActions('jobs', ['fetchJob', 'updateJob', 'clearMessages']),
    async handleSubmit(formData) {
      const result = await this.updateJob({
        id: this.$route.params.id,
        data: { ...formData, id: parseInt(this.$route.params.id) }
      })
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
