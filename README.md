# WorkHive

A full-stack job management application built with .NET 6.0 backend and Vue.js frontend.

## Overview

WorkHive is a comprehensive job management platform that allows users to:
- Browse and search job listings
- Create, edit, and delete job postings
- Manage job bookmarks
- User authentication and authorization
- Admin capabilities for job management

## Tech Stack

### Backend
- **.NET 6.0** - ASP.NET Core Web API
- **Entity Framework Core** - ORM for database operations
- **C#** - Server-side programming language

### Frontend
- **Vue.js 3** - Progressive JavaScript framework
- **Vite** - Next-generation frontend tooling
- **JavaScript** - Client-side scripting

## Project Structure

```
WorkHive/
├── Backend/                 # ASP.NET Core API
│   ├── Controllers/        # API endpoints
│   │   ├── AuthController.cs
│   │   ├── BookmarksController.cs
│   │   └── JobsController.cs
│   ├── Data/              # Database context
│   ├── DTOs/              # Data transfer objects
│   ├── Models/            # Entity models
│   ├── Program.cs         # Application entry point
│   └── WorkHive.Api.csproj
├── Frontend/              # Vue.js application
│   ├── src/
│   │   ├── components/    # Vue components
│   │   ├── views/         # Page views
│   │   ├── router/        # Vue Router configuration
│   │   ├── services/      # API services
│   │   ├── store/         # Vuex state management
│   │   └── App.vue
│   ├── package.json
│   └── vite.config.js
└── WorkHive.sln          # Solution file
```

## Getting Started

### Prerequisites
- [.NET 6.0 SDK](https://dotnet.microsoft.com/download/dotnet/6.0)
- [Node.js](https://nodejs.org/) (v14 or higher)
- [npm](https://www.npmjs.com/) or [yarn](https://yarnpkg.com/)

### Backend Setup

1. Navigate to the Backend directory:
   ```bash
   cd Backend
   ```

2. Restore NuGet packages:
   ```bash
   dotnet restore
   ```

3. Update the database connection string in `appsettings.json` if needed

4. Apply database migrations:
   ```bash
   dotnet ef database update
   ```

5. Run the API server:
   ```bash
   dotnet run
   ```

The API will start at `https://localhost:5001` (or configured port)

### Frontend Setup

1. Navigate to the Frontend directory:
   ```bash
   cd Frontend
   ```

2. Install dependencies:
   ```bash
   npm install
   ```

3. Update the API endpoint in `src/services/api.js` to match your backend URL

4. Start the development server:
   ```bash
   npm run dev
   ```

The application will be accessible at `http://localhost:5173` (or configured Vite port)

## API Endpoints

- **Auth** - User authentication and registration
- **Jobs** - Job listings management
- **Bookmarks** - User bookmark management

## Features

- ✅ User authentication and authorization
- ✅ Job posting management (Create, Read, Update, Delete)
- ✅ Bookmark system for saving jobs
- ✅ Admin controls
- ✅ Responsive Vue.js frontend
- ✅ RESTful API architecture

## Development

### Building for Production

**Backend:**
```bash
cd Backend
dotnet publish -c Release -o ./bin/Release/publish
```

**Frontend:**
```bash
cd Frontend
npm run build
```

## License

This project is provided as-is for educational and development purposes.

## Support

For issues or questions, please create an issue in the project repository.
