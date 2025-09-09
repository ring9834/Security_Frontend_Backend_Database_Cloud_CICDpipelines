<meta name="csrf-token" content="abc123def456ghi789"></meta>

// Get CSRF token from meta tag
function getCSRFToken() {
  return document.querySelector('meta[name="csrf-token"]')?.getAttribute('content');
}

// Include CSRF token in all state-changing requests
async function makeAuthenticatedRequest(url, method = 'POST', data = {}) {
  const csrfToken = getCSRFToken();
  
  if (!csrfToken) {
    throw new Error('CSRF token not found');
  }

  const response = await fetch(url, {
    method: method,
    headers: {
      'Content-Type': 'application/json',
      'X-CSRF-Token': csrfToken, // Common header name
    },
    credentials: 'include', // Include cookies if needed
    body: JSON.stringify(data),
  });

  return response;
}

// Usage
makeAuthenticatedRequest('/api/transfer', 'POST', {
  amount: 100,
  recipient: 'user123'
});