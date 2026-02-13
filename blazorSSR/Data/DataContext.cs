using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using blazorSSR.Entities;
using Microsoft.EntityFrameworkCore;

namespace blazorSSR.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) :base(options)
        {

        }

        public DbSet<BlogPost> BlogPosts => Set<BlogPost>();

    }
} 