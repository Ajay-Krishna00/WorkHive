import { createStore } from 'vuex'
import auth from './modules/auth'
import jobs from './modules/jobs'
import bookmarks from './modules/bookmarks'

export default createStore({
  modules: {
    auth,
    jobs,
    bookmarks
  }
})
