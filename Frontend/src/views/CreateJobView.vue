<template>
  <div>
    <h2 class="mt-4">Create job</h2>

    <AlertMessage 
      :show="!!error" 
      :message="error" 
      type="danger" 
      @close="clearMessages"
    />

    <JobForm 
      :loading="loading"
      :errors="validationErrors"
      submit-text="Save"
      @submit="handleSubmit"
    />
  </div>
</template>

<script>
import { mapGetters, mapActions } from 'vuex'
import JobForm from '../components/JobForm.vue'
import AlertMessage from '../components/AlertMessage.vue'

export default {
  name: 'CreateJobView',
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
    ...mapGetters('jobs', ['loading', 'error'])
  },
  methods: {
    ...mapActions('jobs', ['createJob', 'clearMessages']),
    async handleSubmit(formData) {
      const result = await this.createJob(formData)
      if (result.success) {
        this.$router.push('/jobs/manage')
      }
    }
  }
}
</script>
