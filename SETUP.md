# 🚀 Quick Start Guide

## Prerequisites
- ✅ .NET 8 SDK installed
- ✅ Node.js 20+ installed
- ✅ npm installed

## Step 1: Install Frontend Dependencies

```bash
cd task-manager-frontend
npm install
```

## Step 2: Start the Backend

Open **Terminal 1**:
```bash
cd TaskManager.Api
dotnet run
```

Wait for: `Now listening on: https://localhost:7093`

## Step 3: Start the Frontend

Open **Terminal 2**:
```bash
cd task-manager-frontend
npm run dev
```

Wait for: `Local: http://localhost:5173`

## Step 4: Open in Browser

Go to: **http://localhost:5173**

## ✨ You're Done!

The app is now running. Try:
- Adding tasks
- Toggling completion
- Deleting tasks
- Using filters

---

## 🐛 Troubleshooting

### SSL Certificate Error
If you get HTTPS errors, trust the dev certificate:
```bash
dotnet dev-certs https --trust
```

### Port Already in Use
Change ports in:
- Backend: `TaskManager.Api/Properties/launchSettings.json`
- Frontend: `task-manager-frontend/vite.config.ts`

### CORS Issues
Make sure backend CORS in `Program.cs` includes your frontend port:
```csharp
policy.WithOrigins("http://localhost:5173")
```

