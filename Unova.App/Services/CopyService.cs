namespace Unova.App.Services;

public class CopyService : ICopyService
{
    private readonly IMapper _mapper;
    private readonly UnovaDbContext _context;

    public CopyService(IMapper mapper, UnovaDbContext context)
    {
        _mapper = mapper;
        _context = context;
    }

    public async Task<IEnumerable<CopyReadDto>> GetAll()
    {
        var copies = await _context.Copies
            .AsNoTracking()
            .ProjectTo<CopyReadDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        return copies;
    }

    public Task<PageResponse<CopyReadDto>> GetPage(PageQuery query) =>
        _context.Copies
            .AsNoTracking()
            .ProjectTo<CopyReadDto>(_mapper.ConfigurationProvider)
            .ToPage(query);

    public async Task<CopyReadDto> GetByID(int ID)
    {
        var copy = await _context.Copies
            .AsNoTracking()
            .ProjectTo<CopyReadDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException(Texts.Get("Error.CopyNotFound", ID));

        return copy;
    }

    public async Task<CopyDetailDto> GetDetail(int ID)
    {
        var copy = await _context.Copies
            .AsNoTracking()
            .ProjectTo<CopyDetailDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException(Texts.Get("Error.CopyNotFound", ID));

        return copy;
    }

    public async Task<CopyReadDto> Create(CopyCreateDto dto)
    {
        // Validar que el libro existe
        var bookExists = await _context.Books.AnyAsync(x => x.ID == dto.BookID);
        if (bookExists is false)
            throw new NotFoundException(Texts.Get("Error.BookNotFound", dto.BookID));

        // Validar que no existe un ejemplar duplicado con el mismo código
        var copyExists = await _context.Copies
            .AnyAsync(x => x.Code.Equals(dto.Code));
        if (copyExists)
            throw new BadRequestException(Texts.Get("Error.CopyCodeExists", dto.Code));

        var location = await _context.Locations.FirstOrDefaultAsync(x => x.ID == dto.LocationID)
            ?? throw new NotFoundException(Texts.Get("Error.LocationNotFound", dto.LocationID));

        var totalBooksInLocation = await _context.Copies
            .CountAsync(x => x.LocationID == dto.LocationID);

        if (totalBooksInLocation >= location.Limit)
            throw new BadRequestException(Texts.Get("Error.LocationFull", dto.LocationID, location.Limit));

        var copy = _mapper.Map<Copy>(dto);

        _context.Add(copy);
        await _context.SaveChangesAsync();
        return await GetByID(copy.ID);
    }

    public async Task<CopyReadDto> Update(int ID, CopyUpdateDto dto)
    {
        var copy = await _context.Copies.FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException(Texts.Get("Error.CopyNotFound", ID));

        var duplicated = await _context.Copies.AnyAsync(x => x.ID != ID && x.Code == dto.Code);
        if (duplicated)
            throw new BadRequestException(Texts.Get("Error.CopyCodeExists", dto.Code));

        //Cambiar el libro falsearia el historial de reservas
        if (dto.BookID != copy.BookID)
        {
            if (await _context.Bookings.AnyAsync(x => x.CopyID == ID))
                throw new BadRequestException(Texts.Get("Error.CopyBookLocked", ID));

            if (await _context.Books.AnyAsync(x => x.ID == dto.BookID) is false)
                throw new NotFoundException(Texts.Get("Error.BookNotFound", dto.BookID));
        }

        if (dto.LocationID != copy.LocationID)
        {
            var location = await _context.Locations.FirstOrDefaultAsync(x => x.ID == dto.LocationID)
                ?? throw new NotFoundException(Texts.Get("Error.LocationNotFound", dto.LocationID));

            if (await _context.Copies.CountAsync(x => x.LocationID == dto.LocationID) >= location.Limit)
                throw new BadRequestException(Texts.Get("Error.LocationFull", dto.LocationID, location.Limit));
        }

        if (dto.IsActive is false && await _context.Bookings.AnyAsync(x => x.CopyID == ID && x.Status == EBookingStatus.Active))
            throw new BadRequestException(Texts.Get("Error.CopyHasActiveBooking", ID));

        _mapper.Map<CopyCreateDto, Copy>(dto, copy);
        copy.IsActive = dto.IsActive;

        copy.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return await GetByID(ID);
    }

    public async Task Delete(int ID)
    {
        var copy = await _context.Copies.FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException(Texts.Get("Error.CopyNotFound", ID));

        var copyHasBooking = await _context.Bookings.AnyAsync(x => x.CopyID == ID);

        if (copyHasBooking)
            throw new BadRequestException(Texts.Get("Error.CopyHasBookings", ID));

        _context.Remove(copy);
        await _context.SaveChangesAsync();
    }
}
