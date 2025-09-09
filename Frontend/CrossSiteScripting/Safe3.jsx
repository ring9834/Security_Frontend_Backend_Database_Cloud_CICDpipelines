// On the server or client, validate the q parameter to ensure it only contains expected characters such as alphanumerics and spaces
const query = new URLSearchParams(useLocation().search).get('q') || '';
const isValid = /^[a-zA-Z0-9\s]*$/.test(query);
const safeQuery = isValid ? query : '';