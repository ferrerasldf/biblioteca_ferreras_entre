using BibliotecaFerreras.Domain.Entities;
using BibliotecaFerreras.Domain.Interfaces;
using BibliotecaFerreras.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaFerreras.Infrastructure.Repositories;

public class AutorRepository : BaseRepository<Autor>, IAutorRepository
{
    public AutorRepository(BibliotecaContext context) : base(context)
    {
    }
}
