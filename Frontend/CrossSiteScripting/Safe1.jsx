// Instead of rendering raw HTML, display the query as plain text, which React escapes by default
import React from 'react';
import { useLocation } from 'react-router-dom';

function SearchPage() {
  const query = new URLSearchParams(useLocation().search).get('q') || '';
  return (
    <div>
      <h1>Search Results</h1>
      {/* Safe: React escapes the query automatically */}
      <p>You searched for: {query}</p>
    </div>
  );
}

export default SearchPage;