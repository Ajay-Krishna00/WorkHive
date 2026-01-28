<template>
  <article class="card h-100 shadow-sm">
    <div class="card-body d-flex flex-column">
      <div class="mb-2">
        <h3 class="card-title text-info h5 mb-1">
          {{ job.title }}
          <span v-if="job.companyName" class="text-secondary">- {{ job.companyName }}</span>
        </h3>
        <p class="text-muted mb-2">
          <time :datetime="formattedDateISO">{{ formattedDate }}</time>
          <span v-if="job.location"> · {{ job.location }}</span>
          <span v-if="job.duration"> · {{ job.duration }}</span>
        </p>
      </div>
      <p class="card-text flex-grow-1">{{ job.description }}</p>
      <p v-if="job.sourceName" class="small text-muted mb-3">Source: <span class="fw-semibold">{{ job.sourceName }}</span></p>
      <div class="d-flex flex-wrap gap-2 mt-auto align-items-center">
        <span class="badge bg-secondary">{{ job.type }}</span>
        <div class="ms-auto d-flex gap-2">
          <button 
            v-if="showSaveButton"
            @click="handleSave"
            :class="['btn', job.isSaved ? 'btn-success' : 'btn-outline-secondary']"
            :disabled="job.isSaved || saving"
          >
            {{ job.isSaved ? 'Saved' : 'Save job' }}
          </button>
          <a :href="job.applyUrl" target="_blank" class="btn btn-primary">Apply</a>
        </div>
      </div>
    </div>
  </article>
</template>

<script>
import { mapGetters, mapActions } from 'vuex'

export default {
  name: 'JobCard',
  props: {
    job: {
      type: Object,
      required: true
    }
  },
  data() {
    return {
      saving: false
    }
  },
  computed: {
    ...mapGetters('auth', ['isAuthenticated', 'isUser']),
    formattedDate() {
      if (!this.job.postedDate) return ''
      const date = new Date(this.job.postedDate)
      return date.toLocaleDateString('en-US', { month: 'short', day: '2-digit', year: 'numeric' })
    },
    formattedDateISO() {
      if (!this.job.postedDate) return ''
      return new Date(this.job.postedDate).toISOString().split('T')[0]
    },
    showSaveButton() {
      return this.isAuthenticated && this.isUser
    }
  },
  methods: {
    ...mapActions('bookmarks', ['saveBookmark']),
    async handleSave() {
      this.saving = true
      await this.saveBookmark(this.job.id)
      this.saving = false
    }
  }
}
</script>
