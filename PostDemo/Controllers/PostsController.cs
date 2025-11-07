using Microsoft.AspNetCore.Mvc;
using PostDemo.Models;
using PostDemo.Services;

namespace PostDemo.Controllers
{
    /// <summary>
    /// CONTROLLER: The "C" in MVC - handles HTTP requests and returns responses
    /// This controller demonstrates:
    /// 1. Dependency Injection (IPostService injected via constructor)
    /// 2. HTTP GET handling (Index action)
    /// 3. HTTP POST handling (Create action)
    /// 4. Model binding and validation
    /// 5. Returning views with data
    /// </summary>
    public class PostsController : Controller
    {
        // Service injected via Dependency Injection
        // The interface allows for easy testing and decoupling
        private readonly IPostService _postService;

        // CONSTRUCTOR INJECTION: ASP.NET Core DI automatically provides IPostService
        // This happens because we registered it in Program.cs
        public PostsController(IPostService postService)
        {
            _postService = postService;
        }

        /// <summary>
        /// HTTP GET: /Posts or /Posts/Index
        /// Action method that handles the initial page load
        /// Returns the view with a list of posts
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Call the service to get all posts (external + local)
            // This demonstrates async/await pattern
            var posts = await _postService.GetPostsAsync();
            
            // Return the view with the posts as the model
            // ASP.NET Core will look for Views/Posts/Index.cshtml
            // and pass the posts collection to it
            return View(posts);
        }

        /// <summary>
        /// HTTP POST: /Posts/Create
        /// Action method that handles form submission
        /// Demonstrates model binding, validation, and POST-Redirect-GET pattern
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken] // Security: Prevents CSRF attacks
        public async Task<IActionResult> Create(Post post)
        {
            // MODEL BINDING: ASP.NET Core automatically maps form fields to Post object
            // (Title and Content from the form become post.Title and post.Content)
            
            // MODEL VALIDATION: Check if the model meets validation requirements
            // (checks [Required] attributes from Post model)
            if (!ModelState.IsValid)
            {
                // If validation fails, re-display the form with error messages
                // We need to get posts again to show the list
                var posts = await _postService.GetPostsAsync();
                return View("Index", posts);
            }

            // Validation passed - save the new post
            await _postService.AddPostAsync(post);
            
            // POST-REDIRECT-GET pattern: Redirect to Index to prevent duplicate submissions
            // If user refreshes after submit, they'll just reload the list, not resubmit
            return RedirectToAction(nameof(Index));
        }
    }
}
