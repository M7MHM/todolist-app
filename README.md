```
# todolist-app

A to-do list web app. Early learning project.

- `back/`: ASP.NET Core Web API (JWT auth, EF Core, SQL Server, AutoMapper)
- `front/`: Next.js 16 (React 19, Tailwind CSS 4, TypeScript)

## Run

Backend:

~~~bash
cd back
dotnet user-secrets set "Jwt:Key" "<a long random string, 32+ chars>"
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<your SQL Server connection string>"
dotnet ef database update
dotnet run
~~~

Frontend:

~~~bash
cd front
npm install
npm run dev
```
