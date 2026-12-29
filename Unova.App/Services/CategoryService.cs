namespace Unova.App.Services;

public class CategoryService : ICategoryService
{
    private readonly IMapper _mapper;
    private readonly UnovaDbContext _context;

    public CategoryService(IMapper mapper, UnovaDbContext context)
    {
        _mapper = mapper;
        _context = context;
    }

    public async Task<IEnumerable<CategoryReadDto>> GetAll()
    {
        var categories = await _context.Categories
            .AsNoTracking()
            .ProjectTo<CategoryReadDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        return categories;
    }

    public Task<PageResponse<CategoryReadDto>> GetPage(PageQuery query) =>
        _context.Categories
            .AsNoTracking()
            .ProjectTo<CategoryReadDto>(_mapper.ConfigurationProvider)
            .ToPage(query);

    public async Task<CategoryReadDto> GetByID(int ID)
    {
        var category = await _context.Categories
            .AsNoTracking()
            .ProjectTo<CategoryReadDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(x => x.ID == ID) ??
            throw new NotFoundException(Texts.Get("Error.CategoryNotFound", ID));

        return category;
    }

    public async Task<CategoryDetailDto> GetDetail(int ID)
    {
        var category = await _context.Categories
            .AsNoTracking()
            .ProjectTo<CategoryDetailDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(x => x.ID == ID) ??
            throw new NotFoundException(Texts.Get("Error.CategoryNotFound", ID));

        return category;
    }

    public async Task<CategoryReadDto> Create(CategoryCreateDto dto)
    {
        var categoryExists = await _context.Categories.AnyAsync(x => x.Name.Equals(dto.Name));
        if (categoryExists)
            throw new BadRequestException(Texts.Get("Error.CategoryNameExists", dto.Name));

        var category = _mapper.Map<Category>(dto);

        _context.Add(category);
        await _context.SaveChangesAsync();

        return await GetByID(category.ID);
    }

    public async Task<CategoryReadDto> Update(int ID, CategoryCreateDto dto)
    {
        var category = await _context.Categories.FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException(Texts.Get("Error.CategoryNotFound", ID));

        var duplicated = await _context.Categories.AnyAsync(x => x.ID != ID && x.Name == dto.Name);
        if (duplicated)
            throw new BadRequestException(Texts.Get("Error.CategoryNameExists", dto.Name));


        _mapper.Map(dto, category);

        category.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return await GetByID(ID);
    }

    public async Task Delete(int ID)
    {
        var category = await _context.Categories.FirstOrDefaultAsync(x => x.ID == ID) ??
            throw new NotFoundException(Texts.Get("Error.CategoryNotFound", ID));

        var categoryHasAnyBook = await _context.Books.AnyAsync(x => x.CategoryID == ID);
        if (categoryHasAnyBook)
            throw new BadRequestException(Texts.Get("Error.CategoryHasBooks", ID));

        _context.Remove(category);
        await _context.SaveChangesAsync();
    }
}