using System.Net.Http.Json;
using PostDemo.Models;

namespace PostDemo.Services
{
    /// <summary>
    /// SERVICE LAYER: Handles business logic for posts
    /// Demonstrates HTTP client usage to fetch external data from JSONPlaceholder API
    /// Stores user-submitted posts in memory (no database for this demo)
    /// </summary>
    public class PostService : IPostService
    {
        // IHttpClientFactory is injected via constructor (Dependency Injection)
        // Factory pattern is recommended for creating HttpClient instances
        private readonly IHttpClientFactory _httpClientFactory;
        
        // In-memory storage for user-submitted posts
        // This persists because PostService is registered as Singleton
        private readonly List<Post> _localPosts = new();

        // CONSTRUCTOR INJECTION: ASP.NET Core DI automatically provides the factory
        public PostService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        /// <summary>
        /// Fetches posts from external API and combines with local posts
        /// Demonstrates async/await and HTTP GET request
        /// </summary>
        public async Task<IEnumerable<Post>> GetPostsAsync(CancellationToken ct = default)
        {
            try
            {
                // Create an HttpClient instance from the factory
                var http = _httpClientFactory.CreateClient();
                http.BaseAddress = new Uri("https://jsonplaceholder.typicode.com/");
                
                // HTTP GET request: Fetch 5 sample posts from JSONPlaceholder
                // GetFromJsonAsync automatically deserializes JSON to our object
                var external = await http.GetFromJsonAsync<List<JsonPlaceholderPost>>("posts?_limit=5", ct);

                // Map external API response to our Post model
                // This demonstrates separation between API contract and our domain model
                var mapped = external?.Select(p => new Post
                {
                    Id = p.id,
                    Title = p.title,
                    Content = p.body
                }) ?? Enumerable.Empty<Post>();

                // Combine: external posts first, then local posts (most recent first)
                return mapped.Concat(_localPosts.AsEnumerable().Reverse());
            }
            catch
            {
                // If external API fails (network issue, API down), still return local posts
                // This is basic error handling - could log the exception in production
                return _localPosts.AsEnumerable().Reverse();
            }
        }

        /// <summary>
        /// Adds a new post to in-memory storage
        /// In a real app, this would save to a database
        /// </summary>
        public Task AddPostAsync(Post post, CancellationToken ct = default)
        {
            // Assign a fake negative ID for local posts to differentiate from external posts
            post.Id = -(_localPosts.Count + 1);
            _localPosts.Add(post);
            
            // Return completed task since we're not doing async work here
            // In a real app with database, this would be: await dbContext.SaveChangesAsync()
            return Task.CompletedTask;
        }

        // Private class to match JSONPlaceholder API response structure
        // This is separate from our Post model to decouple external API from our domain
        private class JsonPlaceholderPost
        {
            public int id { get; set; }
            public string title { get; set; } = string.Empty;
            public string body { get; set; } = string.Empty;
        }
    }
}
