<template>
  <div class="my-5">
    <h1>Contact Us</h1>
    <p class="lead">
      Have questions or feedback? We'd love to hear from you!
    </p>
    <div class="row mt-4">
      <div class="col-md-6">
        <h3>Get in Touch</h3>
        <p>
          <strong>Email:</strong> support@workhive.com<br>
          <strong>Phone:</strong> +1 (555) 123-4567
        </p>
        <h3 class="mt-4">Office Address</h3>
        <p>
          Pan apps<br>
          Ernakulam, Kerala<br>
          India
        </p>
      </div>
      <div class="col-md-6">
        <h3>Send us a Message</h3>
        <form @submit.prevent="handleSubmit">
          <div class="mb-3">
            <label for="name" class="form-label">Name</label>
            <input v-model="form.name" type="text" id="name" class="form-control" required>
          </div>
          <div class="mb-3">
            <label for="email" class="form-label">Email</label>
            <input v-model="form.email" type="email" id="email" class="form-control" required>
          </div>
          <div class="mb-3">
            <label for="message" class="form-label">Message</label>
            <textarea v-model="form.message" id="message" class="form-control" rows="4" required></textarea>
          </div>
          <button type="submit" class="btn btn-primary">Send Message</button>
        </form>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  name: 'ContactView',
  data() {
    return {
      form: {
        name: '',
        email: '',
        message: ''
      }
    }
  },
  methods: {
    handleSubmit() {
      alert('Thank you for your message! We will get back to you soon.')
      this.form = { name: '', email: '', message: '' }
    }
  }
}
</script>
