import React, { useState } from 'react';
import axios from 'axios';
// The useMsal hook provides the instance (MSAL instance for interacting with Azure AD) 
// and accounts (an array of signed-in user accounts).
import { useMsal } from '@azure/msal-react';
import { loginRequest } from './authConfig';

function ProfileForm() {
  const { instance, accounts } = useMsal();
  const [email, setEmail] = useState('');
  const [name, setName] = useState('');
  const [message, setMessage] = useState('');

  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      // uses the @azure/msal-react library for authentication with Azure AD
      // The acquireTokenSilent method attempts to silently (without user interaction) acquire an access token from Azure AD for the specified account
      // It checks if a valid token is already cached in the browser (from a previous login) or refreshes it if necessary, without prompting the user to log in again
      // If silent token acquisition fails (no cached token or refresh token expired), it may throw an error, which should be handled
      const accessToken = await instance.acquireTokenSilent({
        ...loginRequest,
        account: accounts[0],
      });
      const response = await axios.post(
        'https://api.example.com/api/profiles',
        { email, name },
        { headers: { Authorization: `Bearer ${accessToken.accessToken}` } }
      );
      setMessage(`Profile created: ${response.data.email}`);
    } catch (error) {
      setMessage('Failed to create profile');
      console.error(error);
    }
  };

  return (
    <form onSubmit={handleSubmit}>
      <input type="email" value={email} onChange={(e) => setEmail(e.target.value)} required />
      <input type="text" value={name} onChange={(e) => setName(e.target.value)} required />
      <button type="submit">Create Profile</button>
      {message && <p>{message}</p>}
    </form>
  );
}