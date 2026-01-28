<template>
  <div class="row justify-content-center">
    <div class="col-md-6 col-lg-5">
      <div class="card shadow-sm mt-4">
        <div class="card-body p-4">
          <h2 class="h4 text-center mb-3">Sign in</h2>

          <form @submit.prevent="handleLogin" novalidate>
            <AlertMessage 
              :show="!!error" 
              :message="error" 
              type="danger" 
              @close="clearError"
            />

            <div class="mb-3">
              <label for="emailOrUsername" class="form-label">Email or Username</label>
              <input 
                v-model="form.emailOrUsername" 
                type="text" 
                id="emailOrUsername" 
                class="form-control"
                required
              />
              <span v-if="validationErrors.emailOrUsername" class="text-danger">
                {{ validationErrors.emailOrUsername }}
              </span>
            </div>

            <div class="mb-3">
              <label for="password" class="form-label">Password</label>
              <input 
                v-model="form.password" 
                type="password" 
                id="password" 
                class="form-control"
                required
              />
              <span v-if="validationErrors.password" class="text-danger">
                {{ validationErrors.password }}
              </span>
            </div>

            <fieldset class="mb-3">
              <legend class="fs-6">Login as</legend>
              <div class="form-check form-check-inline">
                <input 
                  v-model="form.role" 
                  class="form-check-input" 
                  type="radio" 
                  id="roleUser" 
                  value="User"
                />
                <label class="form-check-label" for="roleUser">User</label>
              </div>
              <div class="form-check form-check-inline">
                <input 
                  v-model="form.role" 
                  class="form-check-input" 
                  type="radio" 
                  id="roleAdmin" 
                  value="Admin"
                />
                <label class="form-check-label" for="roleAdmin">Admin</label>
              </div>
            </fieldset>

            <button type="submit" class="btn btn-primary w-100" :disabled="loading">
              <span v-if="loading" class="spinner-border spinner-border-sm me-2" role="status"></span>
              Sign in
            </button>
          </form>

          <div class="text-center mt-3">
            <span>Need an account?</span>
            <router-link to="/register">Sign up</router-link>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { mapGetters, mapActions } from 'vuex'
import AlertMessage from '../components/AlertMessage.vue'

export default {
  name: 'LoginView',
  components: {
    AlertMessage
  },
  data() {
    return {
      form: {
        emailOrUsername: '',
        password: '',
        role: 'User'
      },
      validationErrors: {}
    }
  },
  computed: {
    ...mapGetters('auth', ['loading', 'error'])
  },
  methods: {
    ...mapActions('auth', ['login', 'clearError']),
    validate() {
      this.validationErrors = {}
      if (!this.form.emailOrUsername) {
        this.validationErrors.emailOrUsername = 'Email or Username is required'
      }
      if (!this.form.password) {
        this.validationErrors.password = 'Password is required'
      }
      return Object.keys(this.validationErrors).length === 0
    },
    async handleLogin() {
      if (!this.validate()) return

      const result = await this.login(this.form)
      if (result.success) {
        const returnUrl = this.$route.query.returnUrl || '/'
        this.$router.push(returnUrl)
      }
    }
  }
}
</script>
