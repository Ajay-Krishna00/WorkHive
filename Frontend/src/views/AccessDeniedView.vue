<template>
  <div class="text-center my-5">
    <h1 class="text-danger">Access Denied</h1>
    <p class="lead">You do not have permission to access this page.</p>
    <router-link to="/" class="btn btn-primary">Go to Home</router-link>
  </div>
</template>

<script>
export default {
  name: 'AccessDeniedView'
}
</script>
