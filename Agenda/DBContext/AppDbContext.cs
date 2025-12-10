using Agenda.Classes;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;

namespace Agenda.DBContext
{
    public class AppDbContext: DbContext
    {
        //Lembra-se que Dbset é para as tabelas
        public DbSet<AgendaItens> Agenda => Set<AgendaItens>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) 
        {
            var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "agendaDbApi.db");

            optionsBuilder.UseSqlite($"Data Source={path}");

            base.OnConfiguring(optionsBuilder);
        }

    }
}
