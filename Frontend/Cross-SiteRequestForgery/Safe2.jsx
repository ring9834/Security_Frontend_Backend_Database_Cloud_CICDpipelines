import { useEffect } from 'react';
import axios from 'axios';

// Custom hook for CSRF protection
export const useCSRF = () => {
  useEffect(() => {
    // Set up axios interceptor
    const interceptor = axios.interceptors.request.use((config) => {
      if (['post', 'put', 'delete', 'patch'].includes(config.method)) {
        const token = document.querySelector('meta[name="csrf-token"]')?.content;
        if (token) {
          config.headers['X-CSRF-Token'] = token;
        }
      }
      return config;
    });

    return () => {
      axios.interceptors.request.eject(interceptor);
    };
  }, []);
};

// Component usage
const TransferComponent = () => {
  useCSRF(); // Enable CSRF protection

  const handleTransfer = async () => {
    try {
      await axios.post('/api/transfer', {
        amount: 100,
        recipient: 'user123'
      });
    } catch (error) {
      console.error('Transfer failed', error);
    }
  };

  return <button onClick={handleTransfer}>Transfer</button>;
};