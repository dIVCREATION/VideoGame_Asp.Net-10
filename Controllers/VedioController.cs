using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VideoGame.DTO;

namespace VideoGame.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VedioController : ControllerBase
    {
        [HttpGet]

        public async Task<ActionResult<List<VideoResponse>>> GetList()

        => Ok(await);
