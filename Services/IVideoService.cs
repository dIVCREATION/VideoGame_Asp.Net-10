using VideoGame.DTO;

namespace VideoGame.Services
{
    public interface IVideoService
    {
        Task<List<VideoResponse>> GetAllVideoAsync();
        Task<VideoResponse ? > GetVideoByIdAsync(int id);
        Task<VideoResponse> AddVideoAsync(VideoCreateRequest video);

        Task<bool> UpdateVideoAsync(int id, UpdateVideoRequest video);

        Task<bool> DeleteVideoAsync(int id);


    }
}
 