using CodePulseAPI.Data;
using CodePulseAPI.Models.Domain;
using CodePulseAPI.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace CodePulseAPI.Repositories.Implementation;

public class CategoryRepository : ICategoryRepository
{
    private readonly ApplicationDbContext _dbContext;

    public CategoryRepository(ApplicationDbContext dbContext)
    {
        this._dbContext = dbContext;
    }
    public async Task<Category> CreateAsync(Category category)
    {
        await _dbContext.Categories.AddAsync(category);
        await _dbContext.SaveChangesAsync();

        return category;
    }

    public async Task<Category?> UpdateAsync(Category category)
    {
        var existingCategory =  await _dbContext.Categories.FirstOrDefaultAsync(x => x.Id == category.Id);

        if (existingCategory != null)
        {
            _dbContext.Entry(existingCategory).CurrentValues.SetValues(category);
            await _dbContext.SaveChangesAsync();
            return category;
        }

        return null;
    }

    public async Task<IEnumerable<Category>> GetAllAsync
        (string? query = null, 
        string? sortBy = null, 
        string? sortDirection = null,
        int? pageNumber = 1,
        int? pageSize = 100)
    {
        //QUERY
        var categories = _dbContext.Categories.AsQueryable();

        // FILTERING
        if (string.IsNullOrWhiteSpace(query) == false)
        {
            categories = categories.Where(x => x.Name.Contains(query));
        }

        // SORTING

        if (string.IsNullOrWhiteSpace(sortBy) == false) 
        {
            if (string.Equals(sortBy,"Name", StringComparison.OrdinalIgnoreCase))
            {
                var isAsc = string.Equals(sortDirection, "asc", StringComparison.OrdinalIgnoreCase) ? true : false;

                categories = isAsc ? categories.OrderBy(x=> x.Name) : categories.OrderByDescending(x => x.Name);
            }

            if (string.Equals(sortBy, "URL", StringComparison.OrdinalIgnoreCase))
            {
                var isAsc = string.Equals(sortDirection, "asc", StringComparison.OrdinalIgnoreCase) ? true : false;

                categories = isAsc ? categories.OrderBy(x => x.UrlHandle) : categories.OrderByDescending(x => x.UrlHandle);
            }
        }

        // PAGINATION
        // PAGE NUMBER 1 PAGESIZE 5 - SKIP 0, TAKE 5


        var skipResults = (pageNumber - 1) * pageSize;
        categories = categories.Skip(skipResults ?? 0).Take(pageSize ?? 100);  



        return await categories.ToListAsync();
    }

    public async Task<Category?> GetById(Guid id)
    {
        return await _dbContext.Categories.FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Category?> DeleteAsync(Guid id)
    {
        var existingCategory = await _dbContext.Categories.FirstOrDefaultAsync(x => x.Id == id);

        if (existingCategory is null) {
            return null;
        }

        _dbContext.Categories.Remove(existingCategory);
        await _dbContext.SaveChangesAsync();

        return existingCategory;

    }

    public async Task<int> GetCount()
    {
        return await _dbContext.Categories.CountAsync();
    }
}
