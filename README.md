# 📋 Task Manager - PLC Home Coding Assignment

A full-stack **Task Manager** application built with **.NET 8** (backend) and **React + TypeScript** (frontend).

## ✨ Features

### Core Functionality (Assignment 1 Requirements)

- ✅ **Display list of tasks** - View all your tasks in a beautiful, modern UI
- ✅ **Add tasks** - Create new tasks with descriptions
- ✅ **Toggle completion** - Mark tasks as complete/incomplete
- ✅ **Delete tasks** - Remove tasks you no longer need
- ✅ **Filter tasks** - View All / Active / Completed tasks
- ✅ **LocalStorage persistence** - Tasks are saved locally as fallback
- ✅ **Responsive design** - Works on desktop and mobile
- ✅ **Modern UI** - Built with Tailwind CSS

## 🏗️ Architecture

### Backend (.NET 8)
- **Framework**: ASP.NET Core Web API (.NET 8)
- **Storage**: In-memory storage (no database required)
- **API Style**: Minimal APIs with OpenAPI/Swagger
- **CORS**: Configured for React development
- **Endpoints**:
  - `GET /api/tasks` - Get all tasks
  - `POST /api/tasks` - Create a new task
  - `PUT /api/tasks/{id}` - Update a task
  - `PUT /api/tasks/{id}/toggle` - Toggle task completion
  - `DELETE /api/tasks/{id}` - Delete a task

### Frontend (React + TypeScript)
- **Framework**: React 19 with TypeScript
- **Build Tool**: Vite
- **Styling**: Tailwind CSS
- **HTTP Client**: Axios
- **State Management**: React Hooks (useState, useEffect)
- **Features**: Filter, localStorage, loading states, error handling

## 🚀 Getting Started

### Prerequisites

- **.NET 8 SDK** - [Download here](https://dotnet.microsoft.com/download/dotnet/8.0)
- **Node.js 20+** - [Download here](https://nodejs.org/)
- **npm** (comes with Node.js)

### Running the Application

#### 1. Start the Backend

```bash
cd TaskManager.Api
dotnet run
```

The API will be available at:
- **HTTPS**: https://localhost:7093
- **HTTP**: http://localhost:5026
- **Swagger UI**: https://localhost:7093/swagger

#### 2. Start the Frontend

Open a new terminal:

```bash
cd task-manager-frontend
npm install  # Only needed the first time
npm run dev
```

The React app will be available at:
- **http://localhost:5173**

#### 3. Open in Browser

Navigate to **http://localhost:5173** and start managing your tasks!

## 🧪 Testing

### Test with Swagger UI

1. Go to https://localhost:7093/swagger
2. Try the endpoints:
   - **GET /api/tasks** - View all tasks
   - **POST /api/tasks** - Create a task
   - **PUT /api/tasks/{id}/toggle** - Toggle completion
   - **DELETE /api/tasks/{id}** - Delete a task

### Test with Frontend

1. Open http://localhost:5173
2. Try adding tasks with the input field
3. Click the checkbox to toggle completion
4. Click the trash icon to delete tasks
5. Use filter buttons to view All/Active/Completed tasks

## 📁 Project Structure

```
Pathlock/
├── TaskManager.Api/              # Backend (.NET 8)
│   ├── Models/
│   │   └── TaskItem.cs           # Task model
│   ├── Services/
│   │   └── TaskService.cs        # In-memory storage service
│   ├── DTOs/
│   │   ├── CreateTaskDto.cs      # Create request DTO
│   │   └── UpdateTaskDto.cs      # Update request DTO
│   ├── Program.cs                # API configuration & endpoints
│   └── TaskManager.Api.csproj    # Project file
│
├── task-manager-frontend/        # Frontend (React + TS)
│   ├── src/
│   │   ├── types/
│   │   │   └── Task.ts           # TypeScript types
│   │   ├── services/
│   │   │   └── api.ts            # Axios API client
│   │   ├── App.tsx               # Main component
│   │   ├── main.tsx              # Entry point
│   │   └── index.css             # Tailwind CSS
│   ├── tailwind.config.js
│   ├── vite.config.ts
│   └── package.json
│
└── README.md                     # This file
```

## 🎨 Design Highlights

- **Modern Gradient Background** - Blue to indigo gradient
- **Clean Card Layout** - White cards with subtle shadows
- **Smooth Animations** - Hover effects and transitions
- **Intuitive Controls** - Clear buttons and icons
- **Accessibility** - Keyboard support (Enter to add)
- **Loading States** - Spinner while fetching data
- **Error Handling** - User-friendly error messages
- **Responsive** - Mobile-friendly layout

## 🔒 Security Notes

- **HTTPS**: Backend uses HTTPS in development
- **CORS**: Configured to allow React app origins
- **Validation**: Server-side validation for task descriptions

## 📝 Assignment Checklist

### Assignment 1: Basic Task Manager (10 Credits)

- ✅ Backend using C# (.NET 8)
- ✅ Frontend using React (TypeScript)
- ✅ Model: TaskItem with Id, Description, IsCompleted
- ✅ In-memory storage (no database)
- ✅ RESTful API endpoints
- ✅ Axios for API calls
- ✅ React Hooks for state management
- ✅ Filter tasks (All/Completed/Active) ⭐ Bonus
- ✅ Tailwind CSS ⭐ Bonus
- ✅ localStorage persistence ⭐ Bonus

## 🚀 Deployment Ready

### Backend Deployment (Render/Railway/Azure)
1. Create a new Web Service
2. Set build command: `dotnet publish -c Release`
3. Set start command: `dotnet TaskManager.Api.dll`
4. Environment: Production

### Frontend Deployment (Vercel/Netlify)
1. Connect your GitHub repo
2. Root directory: `task-manager-frontend`
3. Build command: `npm run build`
4. Output directory: `dist`
5. Update API_BASE_URL to production backend URL

## 📚 Technologies Used

### Backend
- ASP.NET Core 8.0
- Minimal APIs
- Swagger/OpenAPI
- CORS

### Frontend
- React 19
- TypeScript 5.9
- Vite 7
- Tailwind CSS 4
- Axios 1.13

## 🤝 Contributing

This is a coding assignment project. Feel free to fork and extend!

## 📄 License

This project is part of the PLC Home Coding Assignment (Oct 2025).

---

**Built with ❤️ using .NET 8 and React**

