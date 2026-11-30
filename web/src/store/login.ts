// free signals: https://194-242-56-10.sslip.io/m/gh
import { defineStore } from 'pinia'
import { ref } from 'vue'

export default defineStore('login', () => {
  const creds = ref({})

  return { creds }
})
