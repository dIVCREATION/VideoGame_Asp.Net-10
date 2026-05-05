using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VideoGame.DTO;
using VideoGame.Services;

namespace VideoGame.Controllers
{


    [Route("api/[controller]")]
    [ApiController]
    public class VedioController(IVideoService service) : ControllerBase
    {
        [HttpGet]

        public async Task<ActionResult<List<VideoResponse>>> GetList()
            => Ok(await service.GetAllVideoAsync());

        [HttpGet("{id}")]

        public async Task<ActionResult<VideoResponse>> GetOneVideo(int id)
        {
            var oneVideo = await service.GetVideoByIdAsync(id);

            if (oneVideo == null)
            {
                return BadRequest("not found");
            }
            return Ok(oneVideo);
        }

        [HttpPost]

        public async Task<ActionResult<VideoResponse>> AddVideo(VideoCreateRequest video)
        {
            var createVideo = await service.AddVideoAsync(video);
            return CreatedAtAction(nameof(GetOneVideo), new { id = createVideo.Id }, createVideo);
        }


    }
}

       

