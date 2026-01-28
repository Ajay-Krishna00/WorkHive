<template>
  <div v-if="show" :class="['alert', alertClass, 'alert-dismissible', 'fade', 'show']" role="alert">
    {{ message }}
    <button type="button" class="btn-close" @click="$emit('close')" aria-label="Close"></button>
  </div>
</template>

<script>
export default {
  name: 'AlertMessage',
  props: {
    show: {
      type: Boolean,
      default: false
    },
    message: {
      type: String,
      default: ''
    },
    type: {
      type: String,
      default: 'info',
      validator: (value) => ['success', 'danger', 'warning', 'info'].includes(value)
    }
  },
  computed: {
    alertClass() {
      return `alert-${this.type}`
    }
  }
}
</script>
