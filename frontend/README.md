# NetDocu Frontend

React + TypeScript Vite client for the NetDocu e-signature workflow.

## Run locally

```bash
npm install
npm run dev
```

Set `VITE_API_URL` to point at the .NET API. Without it, the app uses a small in-browser mock service so auth, dashboard, envelopes, uploading, and signing can be exercised immediately.
