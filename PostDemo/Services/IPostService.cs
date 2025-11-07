using PostDemo.Models;

namespace PostDemo.Services
{
    /// <summary>
    /// SERVICE INTERFACE: Defines the contract for post operations
    /// Using an interface allows for:
    /// 1. Dependency Injection - controllers depend on the interface, not the implementation
    /// 2. Testability - easy to create mock implementations for unit tests
    /// 3. Flexibility - can swap implementations without changing controllers
    /// </summary>
    public interface IPostService
    {
        /// <summary>
        /// Get all posts (external + local)
        /// Returns a Task because this involves async operations (HTTP call)
        /// </summary>
        Task<IEnumerable<Post>> GetPostsAsync(CancellationToken ct = default);
        
        /// <summary>
        /// Add a new post to storage
        /// Returns a Task for consistency (even though current implementation is synchronous)
        /// </summary>
        Task AddPostAsync(Post post, CancellationToken ct = default);
    }
}
