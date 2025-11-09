using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Silaghi_Tania_lab2.Models;

namespace Silaghi_Tania_lab2.Data
{
    public class Silaghi_Tania_lab2Context : DbContext
    {
        public Silaghi_Tania_lab2Context (DbContextOptions<Silaghi_Tania_lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Silaghi_Tania_lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Silaghi_Tania_lab2.Models.Publisher> Publisher { get; set; } = default!;
        public DbSet<Silaghi_Tania_lab2.Models.Author> Author { get; set; } = default!;
        public DbSet<Silaghi_Tania_lab2.Models.Category> Category { get; set; } = default!;
        public DbSet<Silaghi_Tania_lab2.Models.Member> Member { get; set; } = default!;
        public DbSet<Silaghi_Tania_lab2.Models.Borrowing> Borrowing { get; set; } = default!;
    }
}
