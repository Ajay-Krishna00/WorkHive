<template>
  <div class="row justify-content-center">
    <div class="col-md-7 col-lg-6">
      <div class="card shadow-sm mt-4">
        <div class="card-body p-4">
          <h2 class="h4 text-center mb-3">Create an account</h2>

          <form @submit.prevent="handleRegister" novalidate>
            <AlertMessage 
              :show="!!error" 
              :message="error" 
              type="danger" 
              @close="clearError"
            />
            <AlertMessage 
              :show="!!successMessage" 
              :message="successMessage" 
              type="success" 
              @close="successMessage = ''"
            />

            <div class="row g-3">
              <div class="col-md-6">
                <label for="name" class="form-label">Full name</label>
                <input 
                  v-model="form.name" 
                  type="text" 
                  id="name" 
                  class="form-control"
                  required
                />
                <span v-if="validationErrors.name" class="text-danger">
                  {{ validationErrors.name }}
                </span>
              </div>
              <div class="col-md-6">
                <label for="email" class="form-label">Email</label>
                <input 
                  v-model="form.email" 
                  type="email" 
                  id="email" 
                  class="form-control"
                  required
                />
                <span v-if="validationErrors.email" class="text-danger">
                  {{ validationErrors.email }}
                </span>
              </div>
              <div class="col-md-6">
                <label for="phone" class="form-label">Phone</label>
                <input 
                  v-model="form.phone" 
                  type="tel" 
                  id="phone" 
                  class="form-control"
                />
              </div>
              <div class="col-md-6">
                <label for="role" class="form-label">Registering as</label>
                <select v-model="form.role" id="role" class="form-select">
                  <option value="User">User</option>
                  <option value="Admin">Admin</option>
                </select>
              </div>
              <div class="col-md-6">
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
              <div class="col-md-6">
                <label for="confirmPassword" class="form-label">Confirm password</label>
                <input 
                  v-model="form.confirmPassword" 
                  type="password" 
                  id="confirmPassword" 
                  class="form-control"
                  required
                />
                <span v-if="validationErrors.confirmPassword" class="text-danger">
                  {{ validationErrors.confirmPassword }}
                </span>
              </div>
              <div class="col-12">
                <label for="adminAccessCode" class="form-label">Admin access code</label>
                <input 
                  v-model="form.adminAccessCode" 
                  type="text" 
                  id="adminAccessCode" 
                  class="form-control"
                />
                <div class="form-text">Only required for admin accounts.</div>
                <span v-if="validationErrors.adminAccessCode" class="text-danger">
                  {{ validationErrors.adminAccessCode }}
                </span>
              </div>
            </div>

            <button type="submit" class="btn btn-primary w-100 mt-4" :disabled="loading">
              <span v-if="loading" class="spinner-border spinner-border-sm me-2" role="status"></span>
              Create account
            </button>
            <div class="text-center mt-3">
              <span>Already registered?</span>
              <router-link to="/login">Log in</router-link>
            </div>
          </form>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { mapGetters, mapActions } from 'vuex'
import AlertMessage from '../components/AlertMessage.vue'

export default {
  name: 'RegisterView',
  components: {
    AlertMessage
  },
  data() {
    return {
      form: {
        name: '',
        email: '',
        phone: '',
        password: '',
        confirmPassword: '',
        role: 'User',
        adminAccessCode: ''
      },
      validationErrors: {},
      successMessage: ''
    }
  },
  computed: {
    ...mapGetters('auth', ['loading', 'error'])
  },
  methods: {
    ...mapActions('auth', ['register', 'clearError']),
    validate() {
      this.validationErrors = {}
      
      if (!this.form.name) {
        this.validationErrors.name = 'Full name is required'
      }
      if (!this.form.email) {
        this.validationErrors.email = 'Email is required'
      } else if (!/\S+@\S+\.\S+/.test(this.form.email)) {
        this.validationErrors.email = 'Email is invalid'
      }
      if (!this.form.password) {
        this.validationErrors.password = 'Password is required'
      } else if (this.form.password.length < 6) {
        this.validationErrors.password = 'Password must be at least 6 characters'
      }
      if (this.form.password !== this.form.confirmPassword) {
        this.validationErrors.confirmPassword = 'Passwords do not match'
      }
      if (this.form.role === 'Admin' && !this.form.adminAccessCode) {
        this.validationErrors.adminAccessCode = 'Admin access code is required'
      }
      
      return Object.keys(this.validationErrors).length === 0
    },
    async handleRegister() {
      if (!this.validate()) return

      const result = await this.register(this.form)
      if (result.success) {
        this.successMessage = result.message
        setTimeout(() => {
          this.$router.push('/login')
        }, 2000)
      }
    }
  }
}
</script>
