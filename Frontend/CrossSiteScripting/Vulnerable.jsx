// SearchPage.jsx
import React from 'react';
import { useLocation } from 'react-router-dom';

function SearchPage() {
  // Extract query parameter from URL
  const query = new URLSearchParams(useLocation().search).get('q') || '';

  return (
    <div>
      <h1>Search Results</h1>
      {/* Vulnerable: Directly rendering user input as HTML */}
      <p dangerouslySetInnerHTML={{ __html: `You searched for: ${query}` }} />
    </div>
  );
}

export default SearchPage;