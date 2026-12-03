using Microsoft.EntityFrameworkCore;
using Sprint3.Models;

namespace Sprint3.Data;

public class AppDbContext: DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){}
    public DbSet<Pessoa> Pessoas { get; set; }
    public DbSet<Aluno> Alunos { get; set; }
    public DbSet<Professor> Professores { get; set; }
    public DbSet<Sala> Salas { get; set; }
    public DbSet<Nota> Notas { get; set; }
    public DbSet<Diciplina> Diciplinas { get; set; }
    public DbSet <Usuario> Usuarios { get; set; }


}
