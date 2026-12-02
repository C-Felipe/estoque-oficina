using Microsoft.EntityFrameworkCore;

namespace EstoqueOficina.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
}
