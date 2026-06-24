using Microsoft.AspNetCore.Mvc;
using Advertisment.Core.Services;
using Advertisment.Core.Entities;
using Advertisment.Core.DTOs;
using Advertisment.Service;
using Advertisment.Models;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Advertisment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "advertiser, manager")]
    public class AdvertismentController : ControllerBase
    {

        private readonly IAdverService _adverService;
        private readonly IAdvertiserService _advertiserService;
        private readonly IMapper _mapper;
       

        public AdvertismentController(IAdverService adverService, IMapper mapper, IAdvertiserService advertiserService)
        {
            _adverService = adverService;
            _mapper = mapper;
            _advertiserService = advertiserService;
        }


        // GET: api/<AdvertismentController>
        //עובד
        [HttpGet]
        [AllowAnonymous]
        public async Task<List<AdverDTO>> Get()
        {
            var aList = await _adverService.GetAdversAsync();
            var advertisments = _mapper.Map<List<AdverDTO>>(aList);
            return advertisments;
        }

        // GET api/<AdvertismentController>/5
        //עובד
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult> Get(int id)
        {
            var adv = await _adverService.GetAdverByIdAsync(id);
            var a = _mapper.Map<AdverDTO>(adv);
            if (adv == null)
            {
                return NotFound();
            }
            return Ok(a);
        }

        // POST api/<AdvertismentController>
        [HttpPost]
        public async Task<ActionResult> Post([FromBody] AdverPostPutModel newAdver)
        {
            // 1. חילוץ ה-UserId מהטוקן
            var userIdString = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdString))
            {
                return Unauthorized("לא זוהה משתמש בטוקן.");
            }

            int userId = int.Parse(userIdString);

            // 2. מציאת המפרסם שמקושר ל-UserId הזה
            var advertiser = await _advertiserService.GetByUserIdAsync(userId);

            if (advertiser == null)
            {
                return BadRequest("לא נמצא מפרסם עבור המשתמש הנוכחי.");
            }

            // 3. מיפוי ושמירה
            var adver = _mapper.Map<Adver>(newAdver);
            adver.Advertiserid = advertiser.id; // כאן אנחנו קובעים את ה-ID האמיתי
            adver.id = 0; // מוודאים יצירת רשומה חדשה ב-DB
            adver.Advertiser = null;

            var result = await _adverService.AddAdverAsync(adver);
            return Ok(result);
        }

        // PUT api/<AdvertismentController>/id
        //עובד
        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, [FromBody] AdverPostPutModel updateAdver)
        {
            if (id != updateAdver.id)
            {
                return BadRequest("ID in URL does not match ID in body");
            }

            var existingAdver = await _adverService.GetAdverByIdAsync(id);
            if (existingAdver == null)
            {
                return NotFound();
            }

            // הקסם של המאפר: מעדכן את האובייקט הקיים מהנתונים החדשים
            _mapper.Map(updateAdver, existingAdver);

            await _adverService.UpdateAdverAsync(id, existingAdver);
            return Ok(existingAdver);
        }
    }
}
