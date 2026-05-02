using VideoGame.DTO;

namespace VideoGame.Services
{
    public interface IVideoService
    {
        Task<List<VideoResponse>> GetVideoResponsesAsync();
        Task<List<VideoCreateRequest>>
    }
}
 