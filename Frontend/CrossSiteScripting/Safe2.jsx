// If you must render HTML, use a sanitization library like DOMPurify to clean user input
import React from 'react';
import { useLocation } from 'react-router-dom';
import DOMPurify from 'dompurify';

function SearchPage() {
  const query = new URLSearchParams(useLocation().search).get('q') || '';
  // Sanitize the input
  const sanitizedQuery = DOMPurify.sanitize(query);

  return (
    <div>
      <h1>Search Results</h1>
      <p dangerouslySetInnerHTML={{ __html: `You searched for: ${sanitizedQuery}` }} />
    </div>
  );
}

export default SearchPage;