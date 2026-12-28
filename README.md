# Mölnlycke test

A product list: an ASP.NET Core API (`Task`) and an Angular website (`task-frontend`) that shows what the API returns.

## What you need

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Node.js](https://nodejs.org) 22.22, 24.15, 26 or newer

## Run it

Start the API in one terminal:

```
dotnet run --project Task/Task/TaskAPI.csproj
```

Start the website in a second terminal:

```
cd task-frontend
npm install
npm start
```

Then open http://localhost:4200.

The API runs on http://localhost:5249. To see only its data, open http://localhost:5249/Product/GetProducts.

## Test it

```
dotnet test Task/Task.sln
```

```
cd task-frontend
npm test
```

## Settings

- `Task/Task/appsettings.json`: `AllowedOrigins` lists the websites that may call the API from a browser.
- `task-frontend/src/environments/environment.ts`: where the website finds the API.

## Layout

- `Task/Task`: the API, with the sample products in `data.json`
- `Task/TaskServices`: business logic
- `Task/TaskRepository`: database access (kept in memory)
- `Task/TaskTest`: tests for the API
- `task-frontend`: the Angular website
