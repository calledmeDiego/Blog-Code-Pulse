using CodePulseAPI.Data;
using CodePulseAPI.Models.Domain;
using CodePulseAPI.Models.DTO;
using CodePulseAPI.Repositories.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CodePulseAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoriesController(ICategoryRepository categoryRepository)
    {
        this._categoryRepository = categoryRepository;
    }

    [HttpPost]
    [Authorize(Roles = "Writer")]
    public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryRequestDTO request)
    {

        // MAP DTO TO DOMAIN MODEL  
        var category = new Category
        {
            Name = request.Name,
            UrlHandle = request.UrlHandle,
        };

        await _categoryRepository.CreateAsync(category);
        

        // DOMAIN MODEL TO DTO

        var response = new CategoryDTO
        {
            Id = category.Id,
            Name = category.Name,
            UrlHandle = category.UrlHandle,
        };


        return Ok(category);
    }

    // GET: https://localhost:/api/Categories/?query&sortBy=Name&sortDirection=desc
    [HttpGet]
    public async Task<IActionResult> GetAllCategories(
        [FromQuery]  string? query, 
        [FromQuery] string? sortBy, 
        [FromQuery] string? sortDirection,
        [FromQuery] int? pageNumber,
        [FromQuery] int? pageSize)
    {
        var categories = await _categoryRepository.GetAllAsync(query, sortBy, sortDirection, pageNumber, pageSize);

        // MAP DOMAIN MODEL TO DTO

        var response = new List<CategoryDTO>();

        foreach (var category in categories)
        {
            response.Add(new CategoryDTO
            {
                Id=category.Id,
                Name = category.Name,
                UrlHandle = category.UrlHandle,
            });
            
        }

        return Ok(response);
    }


    // GET: {id}
    [HttpGet]
    [Route("{id:Guid}")]
    public async Task<IActionResult> GetCategoryById([FromRoute]Guid id)
    {
        var existingCategory = await _categoryRepository.GetById(id);

        if (existingCategory is null)
        {
            return NotFound();
        }

        var response = new CategoryDTO
        {
            Id = existingCategory.Id,
            Name = existingCategory.Name,
            UrlHandle = existingCategory.UrlHandle,
        };

        return Ok(response);
    }

    //PUT: {id}
    [HttpPut]
    [Route("{id:Guid}")]
    [Authorize(Roles = "Writer")]
    public async Task<IActionResult> EditCategory([FromRoute] Guid id, UpdateCategoryRequestDTO request)
    {
        var category = new Category
        {
            Id = id,
            Name = request.Name,
            UrlHandle = request.UrlHandle,
        };

        category = await _categoryRepository.UpdateAsync(category);
        if(category == null)
        {
            return NotFound();
        }

        // Convert DOMAIN MODEL TO DTO
        var response = new CategoryDTO
        {
            Id = category.Id,
            Name = category.Name,
            UrlHandle = category.UrlHandle,
        };
        return Ok(response);

    }

    [HttpDelete]
    [Route("{id:Guid}")]
    [Authorize(Roles = "Writer")]
    public async Task<IActionResult> DeleteCategory([FromRoute] Guid id)
    {
        var category = await _categoryRepository.DeleteAsync(id);

        if (category is null)
        {
            return NotFound();
        }

        // CONVERT DOMAIN MODEL TO DTO
        var response = new CategoryDTO
        {
            Id = category.Id,
            Name = category.Name,
            UrlHandle = category.UrlHandle,
        };
        return Ok(response);
    }

    // GET: https://localhost:/api/Categories/count

    [HttpGet]
    [Route("count")]
    public async Task<IActionResult> GetCategoriesTotal()
    {
        var count = await _categoryRepository.GetCount();

        return Ok(count);
    }

}
