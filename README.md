# InventoryHub — Full-Stack Capstone Project

**Project:** InventoryHub (Inventory Management System)  
**Stack:** Blazor WebAssembly + ASP.NET Core Minimal API  
**Tools:** Microsoft Copilot + .NET 10

---

## Repository checklist (30 points)

| Criteria | Points | Location |
|----------|--------|----------|
| GitHub repository | 5 | Push this repo to GitHub (see below) |
| Front-end / back-end integration | 5 | `ClientApp/Pages/FetchProducts.razor`, `ClientApp/Services/ProductService.cs` |
| Debug integration issues (CORS, routes, JSON) | 5 | `ServerApp/Program.cs`, `ProductService.cs` |
| Structured JSON API responses | 5 | `ServerApp/Models/`, `/api/productlist` endpoint |
| Performance optimization | 5 | Client + server caching in `ProductService` and `ProductDataService` |
| Reflective summary | 5 | [REFLECTION.md](./REFLECTION.md) |

---

## Project structure

```
FullStackApp/
├── ClientApp/          # Blazor WASM front-end
│   ├── Pages/FetchProducts.razor
│   ├── Services/ProductService.cs
│   └── Models/
├── ServerApp/          # Minimal API back-end
│   ├── Program.cs
│   ├── Services/ProductDataService.cs
│   └── Models/
└── FullStackSolution.sln
```

---

## Activities completed

### Activity 1 — Integration code
- Created `FetchProducts.razor` with `HttpClient` API call logic
- Deserializes JSON into strongly typed `Product` models
- Displays product name and price in the UI

### Activity 2 — Debug integration issues
- Updated API route from `/api/products` to `/api/productlist`
- Added CORS policy in `ServerApp/Program.cs`
- Added try/catch error handling for invalid JSON and HTTP failures

### Activity 3 — JSON structures
- `/api/productlist` returns products with nested `Category` objects
- Shared models on both client and server for consistent serialization

### Activity 4 — Performance optimization
- **Front-end:** `ProductService` caches responses and uses a semaphore to prevent duplicate in-flight requests
- **Back-end:** `ProductDataService` uses `IMemoryCache` with a 30-second TTL
- **Front-end:** Navigating away and back to `/fetchproducts` reuses cached data (verify in Network tab)

---

## Run locally

Open two terminals:

**Terminal 1 — API**
```bash
cd FullStackApp/ServerApp
dotnet run
```
API: http://localhost:5117/api/productlist

**Terminal 2 — Blazor client**
```bash
cd FullStackApp/ClientApp
dotnet run
```
App: http://localhost:5138/fetchproducts

---

## Create GitHub repository

From the `inventoryhub` folder:

```bash
git init
git add .
git commit -m "InventoryHub capstone: Blazor + Minimal API with Copilot-assisted integration"
gh repo create inventoryhub --public --source=. --push
```

Or create a repo manually on GitHub and push:

```bash
git remote add origin https://github.com/YOUR_USERNAME/inventoryhub.git
git branch -M main
git push -u origin main
```

---

## Test the API (Postman or browser)

**GET** `http://localhost:5117/api/productlist`

Expected JSON:

```json
[
  {
    "id": 1,
    "name": "Laptop",
    "price": 1200.5,
    "stock": 25,
    "category": { "id": 101, "name": "Electronics" }
  },
  {
    "id": 2,
    "name": "Headphones",
    "price": 50,
    "stock": 100,
    "category": { "id": 102, "name": "Accessories" }
  }
]
```

---

## Copilot documentation

See inline comments in:
- `ServerApp/Program.cs`
- `ServerApp/Services/ProductDataService.cs`
- `ClientApp/Services/ProductService.cs`
- `ClientApp/Pages/FetchProducts.razor`

Full reflective write-up: [REFLECTION.md](./REFLECTION.md)
