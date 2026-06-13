# InventoryHub — Project Submission

**Project:** InventoryHub Full-Stack Capstone  
**Tools:** Blazor WebAssembly + ASP.NET Core Minimal API + Microsoft Copilot  
**Author:** _[Your name]_  
**Date:** _[Submission date]_  
**GitHub:** _[Your repository URL]_

---

## Rubric checklist (30 points)

| # | Requirement | Status | Evidence |
|---|-------------|--------|----------|
| 1 | GitHub repository created | ☐ Push repo | See README “Create GitHub repository” |
| 2 | Integration code (front-end ↔ back-end) | ✅ | `ClientApp/Pages/FetchProducts.razor`, `ProductService.cs` |
| 3 | Debug integration issues with Copilot | ✅ | CORS in `ServerApp/Program.cs`, route `/api/productlist`, try/catch JSON |
| 4 | JSON structures for API communication | ✅ | `ServerApp/Models/Product.cs`, nested `Category` |
| 5 | Performance optimization with Copilot | ✅ | Client cache + server `IMemoryCache` |
| 6 | Reflective summary | ✅ | [REFLECTION.md](./REFLECTION.md) |

---

## Activity 1 — Integration code

**Front-end:** `ClientApp/Pages/FetchProducts.razor`  
- Fetches products via `ProductService` on `OnInitializedAsync`  
- Deserializes JSON into `Product` models  
- Displays name, price, stock, and category  

**Back-end:** `ServerApp/Program.cs` — `GET /api/productlist`

---

## Activity 2 — Debug fixes

1. **API route:** Client calls `/api/productlist` (not `/api/products`)
2. **CORS:** `app.UseCors(...)` + `builder.Services.AddCors()` in `Program.cs`
3. **Malformed JSON:** try/catch in `ProductService.GetProductsAsync` with UI error display

---

## Activity 3 — JSON structure

Sample API response:

```json
[
  {
    "id": 1,
    "name": "Laptop",
    "price": 1200.5,
    "stock": 25,
    "category": { "id": 101, "name": "Electronics" }
  }
]
```

---

## Activity 4 — Performance + reflection

**Optimizations:**
- `ProductService` — client-side cache, semaphore against duplicate requests
- `ProductDataService` — 30s server memory cache
- Refresh button for explicit reload

**Reflection:** [REFLECTION.md](./REFLECTION.md)

---

## How to run

```bash
# Terminal 1
cd FullStackApp/ServerApp && dotnet run

# Terminal 2
cd FullStackApp/ClientApp && dotnet run
```

Open: http://localhost:5138/fetchproducts

---

## Copilot comment locations

- `ServerApp/Program.cs`
- `ServerApp/Services/ProductDataService.cs`
- `ClientApp/Services/ProductService.cs`
- `ClientApp/Pages/FetchProducts.razor`
