using CodePulseAPI.Models.Domain;
using CodePulseAPI.Models.DTO;
using CodePulseAPI.Repositories.Implementation;
using CodePulseAPI.Repositories.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CodePulseAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BlogPostsController : ControllerBase
{
    private readonly IBlogPostRepository _blogPostRepository;
    private readonly ICategoryRepository _categoryRepository;

    public BlogPostsController(IBlogPostRepository blogPostRepository, ICategoryRepository categoryRepository)
    {
        this._blogPostRepository = blogPostRepository;
        this._categoryRepository = categoryRepository;
    }

    [HttpPost]
    [Authorize(Roles = "Writer")]
    public async Task<IActionResult> CreateBlogPost([FromBody] CreateBlogPostRequestDTO request)
    {
        //CONVERT DTO TO DOMAIN MODEL
        var blogPost = new BlogPost
        {
            Title = request.Title,
            Author = request.Author,
            Content = request.Content,
            FeaturedImageUrl = request.FeaturedImageUrl,   
            IsVisible = request.IsVisible,  
            PublishedDate = request.PublishedDate,
            ShortDescription = request.ShortDescription,
            UrlHandle = request.UrlHandle,
            Categories = new List<Category>()
            

        };

        // BUCLE FOREACH TO CHECK DTO MODEL CATEGORIES GUID THAT BE IDS OF CATEGORIES DOMAIN MODELS
        foreach (var categoryGuid in request.Categories)
        {
            var existingCategory = await _categoryRepository.GetById(categoryGuid);
            if (existingCategory is not null)
            {
                blogPost.Categories.Add(existingCategory);
            }
        }

        blogPost = await _blogPostRepository.CreateAsync(blogPost);

        // CONVERT DOMAIN MODEL TO DTO
        var response = new BlogPostDTO
        {
            Author = blogPost.Author,
            Content = blogPost.Content,
            PublishedDate = blogPost.PublishedDate,
            ShortDescription = blogPost.ShortDescription,
            UrlHandle = blogPost.UrlHandle,
            FeaturedImageUrl = blogPost.FeaturedImageUrl,
            IsVisible = blogPost.IsVisible,
            Id = blogPost.Id,
            Title = blogPost.Title,
            Categories = blogPost.Categories.Select(x => new CategoryDTO
            {
                Id = x.Id,
                Name = x.Name,
                UrlHandle = x.UrlHandle
            }).ToList()


            
        }; 

        return Ok(response);

    }

    [HttpGet]
    public async Task<IActionResult> GetAllBlogPosts()
    {
        var blogPosts = await _blogPostRepository.GetAllAsync();

        // MAP DOMAIN MODEL TO DTO

        var response = new List<BlogPostDTO>();

        foreach (var blogPost in blogPosts)
        {
            response.Add(new BlogPostDTO
            {
                Id = blogPost.Id,
                Title = blogPost.Title,
                PublishedDate = blogPost.PublishedDate,
                ShortDescription = blogPost.ShortDescription,
                UrlHandle = blogPost.UrlHandle,
                Author = blogPost.Author,
                Content = blogPost.Content,
                FeaturedImageUrl= blogPost.FeaturedImageUrl,
                IsVisible = blogPost.IsVisible,
                Categories = blogPost.Categories.Select(x => new CategoryDTO
                {
                    Id = x.Id,
                    Name = x.Name,
                    UrlHandle = x.UrlHandle
                }).ToList()
         
            });

        }

        return Ok(response);
    }

    [HttpGet]
    [Route("{id:Guid}")]
    public async Task<IActionResult> GetBlogPostById(Guid id)
    {
        var blogPost = await _blogPostRepository.GetByIdAsync(id);

        if (blogPost is null)
        {
            return NotFound();
        }

        var response = new BlogPostDTO
        {
            Id = blogPost.Id,
            Title = blogPost.Title,
            PublishedDate = blogPost.PublishedDate,
            ShortDescription = blogPost.ShortDescription,
            UrlHandle = blogPost.UrlHandle,
            Author = blogPost.Author,
            Content = blogPost.Content,
            FeaturedImageUrl = blogPost.FeaturedImageUrl,
            IsVisible = blogPost.IsVisible,
            Categories = blogPost.Categories.Select(x => new CategoryDTO
            {
                Id = x.Id,
                Name = x.Name,
                UrlHandle = x.UrlHandle
            }).ToList()
        };

        return Ok(response);

    }

    // GET: {AOIBASEURL}/api/blogposts/{urlhandle}
    [HttpGet]
    [Route("{urlHandle}")]
    public async Task<IActionResult> GetBlogPostByUrlHandle([FromRoute] string urlHandle)
    {

        //GET BLOGPOST DETAILS FROM REPOSITORY
        var blogPost = await _blogPostRepository.GetByUrlHandleAsync(urlHandle);

        if (blogPost is null)
        {
            return NotFound();
        }

        var response = new BlogPostDTO
        {
            Id = blogPost.Id,
            Title = blogPost.Title,
            PublishedDate = blogPost.PublishedDate,
            ShortDescription = blogPost.ShortDescription,
            UrlHandle = blogPost.UrlHandle,
            Author = blogPost.Author,
            Content = blogPost.Content,
            FeaturedImageUrl = blogPost.FeaturedImageUrl,
            IsVisible = blogPost.IsVisible,
            Categories = blogPost.Categories.Select(x => new CategoryDTO
            {
                Id = x.Id,
                Name = x.Name,
                UrlHandle = x.UrlHandle
            }).ToList()
        };

        return Ok(response);

    }


    [HttpPut]
    [Route("{id:Guid}")]
    [Authorize(Roles = "Writer")]
    public async Task<IActionResult> UpdateBlogPost([FromRoute]Guid id, UpdateBlogPostRequestDTO request)
    {
        // CONVERT DTO TO DOMAIN MODEL
        var blogPost = new BlogPost
        {
            Id = id,
            Title = request.Title,
            PublishedDate = request.PublishedDate,
            ShortDescription = request.ShortDescription,
            UrlHandle = request.UrlHandle,
            Author = request.Author,
            Content = request.Content,
            FeaturedImageUrl = request.FeaturedImageUrl,
            IsVisible = request.IsVisible,
            Categories = new List<Category>()
        };

        // FOREACH 
        foreach (var categoryGuid in request.Categories)
        {
            var existingCategory = await _categoryRepository.GetById(categoryGuid);

            if (existingCategory != null) {
                blogPost.Categories.Add(existingCategory);
            }            
        }

        //REPOSITORY TO UPDATE BLOGPOST DOMAIN MODEL
        var updateBlogPost = await _blogPostRepository.UpdateAsync(blogPost);

        if (updateBlogPost == null)
        {
            return NotFound();
        }

        // CONVERT DOMAIN MODEL TO  DTO

        var response = new BlogPostDTO
        {
            Id = blogPost.Id,
            Title = blogPost.Title,
            PublishedDate = blogPost.PublishedDate,
            ShortDescription = blogPost.ShortDescription,
            UrlHandle = blogPost.UrlHandle,
            Author = blogPost.Author,
            Content = blogPost.Content,
            FeaturedImageUrl = blogPost.FeaturedImageUrl,
            IsVisible = blogPost.IsVisible,
            Categories = blogPost.Categories.Select(x => new CategoryDTO
            {
                Id = x.Id,
                Name = x.Name,
                UrlHandle = x.UrlHandle
            }).ToList()
        };

        return Ok(response);


    }

    [HttpDelete]
    [Route("{id:Guid}")]
    [Authorize(Roles = "Writer")]
    public async Task<IActionResult> DeleteBlogPost([FromRoute]Guid id)
    {
        var deletedBlogPost = await _blogPostRepository.DeleteAsync(id);

        if (deletedBlogPost == null)
        {
            return NotFound();
        }

        // CONVERT DOMAIN MODEL TO DTO

        var response = new BlogPostDTO
        {
            Id = deletedBlogPost.Id,
            Author = deletedBlogPost.Author,
            Content = deletedBlogPost.Content,
            PublishedDate = deletedBlogPost.PublishedDate,
            ShortDescription = deletedBlogPost.ShortDescription,
            FeaturedImageUrl = deletedBlogPost.FeaturedImageUrl,
            UrlHandle = deletedBlogPost.UrlHandle,
            IsVisible=deletedBlogPost.IsVisible,
            Title = deletedBlogPost.Title,  
        };

        return Ok(response);
    }

    
}
