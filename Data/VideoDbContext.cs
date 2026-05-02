using Microsoft.EntityFrameworkCore;
using VideoGame.Model;

namespace VideoGame.Data;


    public class VideoDbContext(DbContextOptions<VideoDbContext> options) : DbContext(options)

    {


    public DbSet<Video> Videos => Set<Video>();
}

  