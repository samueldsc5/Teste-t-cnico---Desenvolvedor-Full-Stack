using System.Collections.Generic;
using System.Reflection.Emit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using ReactApp1.Server.Model;

namespace ReactApp1.Server
{
    internal class MyContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-4P2PSHR;Database=COMPRAS;User Id=sa;Password=Samuel1234;Trusted_Connection=True;Encrypt=False;");
        }
        public DbSet<Pessoa> Pessoas { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Transacao> Transacoes { get; set; }

        #region Required
        #endregion
    }

} 
