// In Azure Portal, create an Application Gateway with WAF enabled.
// Configure a backend pool pointing to the App Service (https://api.example.com).
// Enable OWASP 3.2 ruleset to block SQL injection and XSS attempts.

// C# Integration: No code changes needed; the WAF inspects incoming requests before they reach the App Service.
// WAF blocks malicious requests (SQL injection attempts in query parameters) before they reach the backend.
