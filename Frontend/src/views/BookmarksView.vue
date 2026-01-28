<template>
  <div>
    <h1 class="mb-4">Saved Jobs</h1>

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

    <div v-else-if="bookmarks.length === 0" class="alert alert-info">
      You have not saved any jobs yet.
    </div>

    <div v-else class="row row-cols-1 row-cols-md-2 row-cols-xl-3 g-4">
      <div v-for="bookmark in bookmarks" :key="bookmark.bookmarkId" class="col">
        <BookmarkCard :bookmark="bookmark" />
      </div>
    </div>
  </div>
</template>

<script>
import { mapGetters, mapActions } from 'vuex'
import BookmarkCard from '../components/BookmarkCard.vue'
import AlertMessage from '../components/AlertMessage.vue'

export default {
  name: 'BookmarksView',
  components: {
    BookmarkCard,
    AlertMessage
  },
  computed: {
    ...mapGetters('bookmarks', ['bookmarks', 'loading', 'error', 'successMessage'])
  },
  methods: {
    ...mapActions('bookmarks', ['fetchBookmarks', 'clearMessages'])
  },
  mounted() {
    this.fetchBookmarks()
  }
}
</script>
