// main.js
import Vue from 'vue';
import axios from 'axios';

// CSRF plugin
const CSRFPlugin = {
  install(Vue) {
    // Add CSRF token to all modifying requests
    axios.interceptors.request.use((config) => {
      if (['post', 'put', 'delete', 'patch'].includes(config.method)) {
        const token = document.querySelector('meta[name="csrf-token"]')?.content;
        if (token) {
          config.headers['X-CSRF-Token'] = token;
        }
      }
      return config;
    });
  }
};

Vue.use(CSRFPlugin);