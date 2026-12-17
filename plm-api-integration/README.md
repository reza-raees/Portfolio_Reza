# API integration (VB.NET)

Clients for the Infor Document Management (IDM) REST API, called from Optiva workflows. Endpoints and credentials are read from system profile settings, not stored in the code.

| Script | What it does |
|---|---|
| API for Generating IDM Reports (On-premise) | Gets an OAuth2 token, sends the report data to IDM, starts report generation and polls the job until the document is ready. |
| API for Deleting IDM Reports | Gets an OAuth2 token, finds a stored report by name with an IDM XQuery search, extracts its PID from the XML response and deletes it. |
