<template>
  <form @submit.prevent="$emit('submit', formData)" class="mt-3 pb-5">
    <div class="row g-3">
      <div class="col-md-8">
        <label for="title" class="form-label">Job title</label>
        <input 
          v-model="formData.title" 
          type="text" 
          id="title" 
          class="form-control" 
          required
        />
        <span v-if="errors.title" class="text-danger">{{ errors.title }}</span>
      </div>
      <div class="col-md-4">
        <label for="type" class="form-label">Type</label>
        <input v-model="formData.type" type="text" id="type" class="form-control" />
      </div>
      <div class="col-md-6">
        <label for="companyName" class="form-label">Company name</label>
        <input v-model="formData.companyName" type="text" id="companyName" class="form-control" />
      </div>
      <div class="col-md-6">
        <label for="sourceName" class="form-label">Source name</label>
        <input v-model="formData.sourceName" type="text" id="sourceName" class="form-control" />
      </div>
      <div class="col-md-6">
        <label for="location" class="form-label">Location</label>
        <input v-model="formData.location" type="text" id="location" class="form-control" />
      </div>
      <div class="col-md-3">
        <label for="duration" class="form-label">Duration (e.g. 6 months)</label>
        <input v-model="formData.duration" type="text" id="duration" class="form-control" />
      </div>
      <div class="col-md-3">
        <label for="postedDate" class="form-label">Posted date</label>
        <input v-model="formData.postedDate" type="date" id="postedDate" class="form-control" />
      </div>
      <div class="col-md-6">
        <label for="salaryRange" class="form-label">Salary range</label>
        <input v-model="formData.salaryRange" type="text" id="salaryRange" class="form-control" />
      </div>
      <div class="col-md-6">
        <label for="applyUrl" class="form-label">Apply URL</label>
        <input 
          v-model="formData.applyUrl" 
          type="url" 
          id="applyUrl" 
          class="form-control" 
          required
        />
        <span v-if="errors.applyUrl" class="text-danger">{{ errors.applyUrl }}</span>
      </div>
      <div class="col-12">
        <label for="description" class="form-label">Description</label>
        <textarea 
          v-model="formData.description" 
          id="description" 
          class="form-control" 
          rows="4"
          required
        ></textarea>
        <span v-if="errors.description" class="text-danger">{{ errors.description }}</span>
      </div>
      <div class="col-12">
        <div class="form-check">
          <input 
            v-model="formData.isActive" 
            type="checkbox" 
            id="isActive" 
            class="form-check-input"
          />
          <label for="isActive" class="form-check-label">Active</label>
        </div>
      </div>
    </div>
    <div class="mt-4 d-flex gap-2">
      <button type="submit" class="btn btn-primary" :disabled="loading">
        {{ submitText }}
      </button>
      <router-link to="/jobs/manage" class="btn btn-outline-secondary">Cancel</router-link>
    </div>
  </form>
</template>

<script>
export default {
  name: 'JobForm',
  props: {
    initialData: {
      type: Object,
      default: () => ({
        title: '',
        description: '',
        location: '',
        type: '',
        duration: '',
        salaryRange: '',
        applyUrl: '',
        postedDate: new Date().toISOString().split('T')[0],
        companyName: '',
        sourceName: '',
        isActive: true
      })
    },
    submitText: {
      type: String,
      default: 'Save'
    },
    loading: {
      type: Boolean,
      default: false
    },
    errors: {
      type: Object,
      default: () => ({})
    }
  },
  data() {
    return {
      formData: { ...this.initialData }
    }
  },
  watch: {
    initialData: {
      handler(newVal) {
        this.formData = { ...newVal }
      },
      deep: true
    }
  }
}
</script>
