# PostDemo — Minimal ASP.NET Core MVC sample

This sample demonstrates the MVC pattern and HTTP client usage in ASP.NET Core. Perfect for understanding the request flow and explaining in interviews.

## 🎯 What This Demonstrates

- **MVC Pattern**: Model (Post.cs), View (Index.cshtml), Controller (PostsController)
- **Dependency Injection**: Services registered in Program.cs and injected into controllers
- **HTTP Client**: Using IHttpClientFactory to make external API calls
- **Model Binding**: Form data automatically mapped to C# objects
- **Model Validation**: Data annotations for validation rules
- **Async/Await**: Asynchronous programming with Tasks
- **POST-Redirect-GET**: Proper pattern to prevent duplicate form submissions
- **Tag Helpers**: Razor syntax for generating HTML
- **Anti-CSRF**: Security tokens to prevent cross-site request forgery

## 📋 Request Flow (for interviews)

### GET Request (Loading the page)
```
1. Browser → GET http://localhost:5000/
2. Routing → Matches to PostsController.Index() 
3. Controller → Calls _postService.GetPostsAsync()
4. Service → Makes HTTP GET to JSONPlaceholder API
5. Service → Returns external posts + local posts
6. Controller → Passes posts to View
7. View → Renders HTML with post list + form
8. Browser ← Receives HTML page
```

### POST Request (Submitting a new post)
```
1. Browser → POST http://localhost:5000/Posts/Create (with form data)
2. Routing → Matches to PostsController.Create()
3. Model Binding → Maps form fields to Post object
4. Validation → Checks [Required] attributes
5. Controller → Calls _postService.AddPostAsync()
6. Service → Stores post in memory
7. Controller → Returns RedirectToAction("Index")
8. Browser ← Receives 302 redirect to /Posts
9. Browser → Automatically makes GET /Posts (repeat GET flow)
```

## 🔧 How to run

1. Ensure you have the .NET SDK (8.0+) installed.
2. From PowerShell, navigate to the project folder and run:

```powershell
cd C:\example\PostDemo
dotnet run --urls "http://localhost:5000"
```

Alternatively, from `C:\example`:

```powershell
dotnet run --project PostDemo\PostDemo.csproj --urls "http://localhost:5000"
```

Open http://localhost:5000 in your browser. The home page shows a small list of sample posts fetched from JSONPlaceholder and a form to submit a new post (saved in memory).

## 📁 File Structure & Responsibilities

```
PostDemo/
├── Program.cs                    # App startup, DI configuration, middleware pipeline
├── Models/
│   └── Post.cs                  # MODEL: Data structure with validation attributes
├── Controllers/
│   └── PostsController.cs       # CONTROLLER: Handles HTTP requests, coordinates Model & View
├── Views/
│   ├── Shared/
│   │   └── _Layout.cshtml       # Shared layout (header, common HTML)
│   ├── Posts/
│   │   └── Index.cshtml         # VIEW: Displays posts and form
│   └── _ViewImports.cshtml      # Enables Tag Helpers for all views
├── Services/
│   ├── IPostService.cs          # Interface (contract) for post operations
│   └── PostService.cs           # SERVICE: Business logic, HTTP client usage
└── wwwroot/
    └── css/
        └── site.css             # Static CSS file
```

## 🎓 Key Concepts (Interview Talking Points)

### 1. **MVC Pattern**
- **Model** (`Post.cs`): Represents the data structure and validation rules
- **View** (`Index.cshtml`): Displays data to users, accepts input
- **Controller** (`PostsController.cs`): Handles requests, coordinates between Model and View

### 2. **Dependency Injection**
- Services registered in `Program.cs` with `builder.Services.AddSingleton<IPostService, PostService>()`
- Automatically injected into controllers via constructor
- Benefits: Loose coupling, testability, easier to swap implementations

### 3. **HTTP Client Best Practices**
- Use `IHttpClientFactory` instead of creating `new HttpClient()`
- Avoids socket exhaustion issues
- Supports named and typed clients

### 4. **Model Binding**
- Form fields (`name="Title"`) automatically map to C# properties (`post.Title`)
- ASP.NET Core handles the conversion

### 5. **Singleton vs Scoped Lifetime**
- **Singleton**: One instance for the entire application (used for `PostService`)
- **Scoped**: One instance per HTTP request (default for most services)
- In-memory list persists because `PostService` is singleton

### 6. **Async/Await**
- All I/O operations (HTTP calls, database) should be async
- Improves scalability by freeing up threads while waiting
- Always use `async Task<T>` for async methods

### 7. **Security**
- `[ValidateAntiForgeryToken]`: Prevents CSRF attacks
- `@Html.AntiForgeryToken()`: Generates hidden token in form

## 📚 Files of interest

- `Program.cs` — app startup and DI registration
- `Services/PostService.cs` — uses HttpClient to fetch sample posts
- `Controllers/PostsController.cs` — GET list and POST create actions
- `Views/Posts/Index.cshtml` — list + submission form
