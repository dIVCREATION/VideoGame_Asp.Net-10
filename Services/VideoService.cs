using VideoGame.DTO;
using VideoGame.Model;
using VideoGame.Data;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata.Ecma335;

namespace VideoGame.Services
{
    public class VideoService(VideoDbContext context) : IVideoService
    {
        public async Task<VideoResponse> AddVideoAsync(VideoCreateRequest video)
        {
            var newvideo = new Video
            {
                Name = video.Name,
                Game = video.Game,
                Role = video.Role,

            };
            context.Videos.Add(newvideo);
            await context.SaveChangesAsync();

            return new VideoResponse
            {
                Id = newvideo.Id,
                Name = newvideo.Name,
                Game = newvideo.Game,
                Role = newvideo.Role,
            };

        }

        public async Task<bool> DeleteVideoAsync(int id)
        {
            var videoToDelete = await context.Videos.FindAsync(id);
            if (videoToDelete == null)
            {
                return false;
            }
            context.Videos.Remove(videoToDelete);
            await context.SaveChangesAsync();
            return true;
        }

        public async  Task<List<VideoResponse>> GetAllVideoAsync()
        =>  await context.Videos.Select(c => new VideoResponse {
                Id = c.Id,
                Name = c.Name,
                Game = c.Game,
                Role = c.Role,
            }
                ).ToListAsync();

        

        public  async Task<VideoResponse?> GetVideoByIdAsync(int id) => 
            
            await context.Videos.Where(c => c.Id == id).Select(c => new VideoResponse {
                Id = c.Id,
                Name = c.Name,
                Game = c.Game,
                Role = c.Role }).FirstOrDefaultAsync();
        

        public async Task<bool> UpdateVideoAsync(int id, UpdateVideoRequest video)
        {
            var existingVideo = await context.Videos.FindAsync(id);

            if(existingVideo == null)
            {
                return false;
            }
            existingVideo.Name = video.Name;
            existingVideo.Game = video.Game;
            existingVideo.Role = video.Role;

            await context.SaveChangesAsync();
            return true;
            
        }
    }

}
