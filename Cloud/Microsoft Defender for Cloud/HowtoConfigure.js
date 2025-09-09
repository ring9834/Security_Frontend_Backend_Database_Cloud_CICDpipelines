// In Azure Portal, enable Defender for SQL and App Service plans.
// Configure alerts for suspicious database activities (such as unusual query patterns).

// Defender detects a high volume of failed SQL queries, indicating a potential injection attack.

// Integrate with Azure Monitor to query logs
// AzureDiagnostics
// | where ResourceType == "SQLDATABASES" and Category == "SQLSecurityAuditEvents"
// | where statement_s contains "DROP TABLE"