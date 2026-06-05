using Microsoft.EntityFrameworkCore;

class SerpicoDb : DbContext
{
    public SerpicoDb(DbContextOptions<SerpicoDb> options) : base(options) { }

    public DbSet<AlPacino> AlPacinos => Set<AlPacino>();
}

