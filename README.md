
# 🎫 Smart Customer Support System

AI-powered ticket management with clean architecture.

```
Frontend  →  React 19 · TypeScript · MUI · Redux Toolkit · Zod
Backend   →  ASP.NET Core Minimal API · .NET 7 · JWT · Swagger
AI        →  OpenAI GPT summaries (with mock fallback)
```

---

## 🖼️ Flow

```
[ React + MUI + Redux ]
         ↓
[ Axios Interceptors (auto JWT + 401 handling) ]
         ↓
[ Minimal API + Middleware (errors, logging) ]
         ↓
[ Service Layer (interface-based DI) ]
         ↓
[ Thread-safe JSON Storage + Email + AI Summary ]
```

---

## ✨ Highlights

- 🤖 **AI Summaries** — OpenAI GPT generates ticket summaries automatically
- 🔐 **JWT Auth** — role-based access (Admin / User)
- 📊 **MUI DataGrid** — sorting, pagination, debounced search
- 📎 **File Upload** — FormData image attachments
- ✅ **Zod + React Hook Form** — type-safe validation
- 📧 **Email Notifications** — MailKit async alerts on status changes
- 🧱 **Clean Architecture** — DTOs, Entities, Services, Endpoints, Middleware, Extensions
- 📖 **Swagger** — built-in API docs at `/swagger`

---

## 🧪 Test Users

```
👤 User:   user  / user123
🔐 Admin:  admin / admin123
```

---

## ▶️ Run

```bash
# Backend
cd Backend && dotnet run        # → http://localhost:5212

# Frontend
cd Frontend && npm i && npm run dev   # → http://localhost:5173
```
