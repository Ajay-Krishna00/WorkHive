import { createRouter, createWebHistory } from 'vue-router'
import store from '../store'

const routes = [
  {
    path: '/',
    name: 'Home',
    component: () => import('../views/HomeView.vue')
  },
  {
    path: '/about',
    name: 'About',
    component: () => import('../views/AboutView.vue')
  },
  {
    path: '/contact',
    name: 'Contact',
    component: () => import('../views/ContactView.vue')
  },
  {
    path: '/login',
    name: 'Login',
    component: () => import('../views/LoginView.vue'),
    meta: { guest: true }
  },
  {
    path: '/register',
    name: 'Register',
    component: () => import('../views/RegisterView.vue'),
    meta: { guest: true }
  },
  {
    path: '/bookmarks',
    name: 'Bookmarks',
    component: () => import('../views/BookmarksView.vue'),
    meta: { requiresAuth: true, role: 'User' }
  },
  {
    path: '/jobs/manage',
    name: 'ManageJobs',
    component: () => import('../views/ManageJobsView.vue'),
    meta: { requiresAuth: true, role: 'Admin' }
  },
  {
    path: '/jobs/create',
    name: 'CreateJob',
    component: () => import('../views/CreateJobView.vue'),
    meta: { requiresAuth: true, role: 'Admin' }
  },
  {
    path: '/jobs/edit/:id',
    name: 'EditJob',
    component: () => import('../views/EditJobView.vue'),
    meta: { requiresAuth: true, role: 'Admin' }
  },
  {
    path: '/jobs/delete/:id',
    name: 'DeleteJob',
    component: () => import('../views/DeleteJobView.vue'),
    meta: { requiresAuth: true, role: 'Admin' }
  },
  {
    path: '/access-denied',
    name: 'AccessDenied',
    component: () => import('../views/AccessDeniedView.vue')
  }
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

router.beforeEach((to, from, next) => {
  const isAuthenticated = store.getters['auth/isAuthenticated']
  const userRole = store.getters['auth/userRole']

  if (to.meta.requiresAuth && !isAuthenticated) {
    next({ name: 'Login', query: { returnUrl: to.fullPath } })
  } else if (to.meta.requiresAuth && to.meta.role && to.meta.role !== userRole) {
    next({ name: 'AccessDenied' })
  } else if (to.meta.guest && isAuthenticated) {
    next({ name: 'Home' })
  } else {
    next()
  }
})

export default router
