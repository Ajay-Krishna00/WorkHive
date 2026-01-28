<template>
  <article class="card h-100 shadow-sm">
    <div class="card-body d-flex flex-column">
      <div class="mb-2">
        <h3 class="card-title text-info h5 mb-1">{{ bookmark.title }}</h3>
        <p class="text-muted mb-2">
          <span v-if="bookmark.company" class="me-2">{{ bookmark.company }}</span>
          <time v-if="bookmark.postedDate" :datetime="formattedDateISO">
            Posted {{ formattedDate }}
          </time>
        </p>
      </div>
      <p v-if="bookmark.location" class="card-text text-muted">Location: {{ bookmark.location }}</p>
      <div class="mt-auto d-flex flex-wrap gap-2 align-items-center">
        <span class="badge bg-secondary">{{ bookmark.type }}</span>
        <div class="ms-auto d-flex gap-2">
          <button 
            @click="handleRemove"
            class="btn btn-outline-danger"
            :disabled="removing"
          >
            Remove
          </button>
          <a :href="bookmark.applyUrl" target="_blank" class="btn btn-primary">Apply</a>
        </div>
      </div>
      <p v-if="bookmark.sourceName" class="small text-muted mt-3">Source: {{ bookmark.sourceName }}</p>
    </div>
  </article>
</template>

<script>
import { mapActions } from 'vuex'

export default {
  name: 'BookmarkCard',
  props: {
    bookmark: {
      type: Object,
      required: true
    }
  },
  data() {
    return {
      removing: false
    }
  },
  computed: {
    formattedDate() {
      if (!this.bookmark.postedDate) return ''
      const date = new Date(this.bookmark.postedDate)
      return date.toLocaleDateString('en-US', { month: 'short', day: '2-digit', year: 'numeric' })
    },
    formattedDateISO() {
      if (!this.bookmark.postedDate) return ''
      return new Date(this.bookmark.postedDate).toISOString().split('T')[0]
    }
  },
  methods: {
    ...mapActions('bookmarks', ['removeBookmark']),
    async handleRemove() {
      this.removing = true
      await this.removeBookmark(this.bookmark.bookmarkId)
      this.removing = false
    }
  }
}
</script>
