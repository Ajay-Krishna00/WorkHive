<template>
  <header>
    <nav class="navbar navbar-expand-sm navbar-toggleable-sm navbar-light bg-white border-bottom box-shadow mb-3">
      <div class="container-fluid">
        <router-link class="navbar-brand" to="/">workhive</router-link>
        <button 
          class="navbar-toggler" 
          type="button" 
          data-bs-toggle="collapse" 
          data-bs-target="#navbarSupportedContent"
          aria-controls="navbarSupportedContent" 
          aria-expanded="false" 
          aria-label="Toggle navigation"
        >
          <span class="navbar-toggler-icon"></span>
        </button>
        <div class="navbar-collapse collapse d-sm-inline-flex justify-content-between" id="navbarSupportedContent">
          <ul class="navbar-nav flex-grow-1">
            <li class="nav-item">
              <router-link class="nav-link text-dark" to="/">Home</router-link>
            </li>
            <li class="nav-item">
              <router-link class="nav-link text-dark" to="/about">About</router-link>
            </li>
            <li class="nav-item">
              <router-link class="nav-link text-dark" to="/contact">Contact</router-link>
            </li>
            <li v-if="isAuthenticated && isUser" class="nav-item">
              <router-link class="nav-link text-dark" to="/bookmarks">Saved Jobs</router-link>
            </li>
            <li v-if="isAdmin" class="nav-item">
              <router-link class="nav-link text-dark" to="/jobs/manage">Manage Jobs</router-link>
            </li>
          </ul>
          <ul class="navbar-nav ms-auto">
            <template v-if="isAuthenticated">
              <li class="nav-item d-flex align-items-center me-2">
                <span class="navbar-text">Hello, {{ userName }}!</span>
              </li>
              <li class="nav-item">
                <button @click="handleLogout" class="btn btn-link nav-link">Logout</button>
              </li>
            </template>
            <template v-else>
              <li class="nav-item">
                <router-link class="nav-link text-dark" to="/login">Login</router-link>
              </li>
              <li class="nav-item">
                <router-link class="nav-link text-dark" to="/register">Register</router-link>
              </li>
            </template>
          </ul>
        </div>
      </div>
    </nav>
  </header>
</template>

<script>
import { mapGetters, mapActions } from 'vuex'

export default {
  name: 'AppHeader',
  computed: {
    ...mapGetters('auth', ['isAuthenticated', 'userName', 'isAdmin', 'isUser'])
  },
  methods: {
    ...mapActions('auth', ['logout']),
    handleLogout() {
      this.logout()
      this.$router.push('/')
    }
  }
}
</script>
