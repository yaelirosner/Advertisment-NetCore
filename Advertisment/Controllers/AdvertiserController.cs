using Microsoft.AspNetCore.Mvc;
using Advertisment.Core.Services;
using Advertisment.Core.Entities;
using Advertisment.Service;
using Advertisment.Models;
using AutoMapper;
using Advertisment.Core.DTOs;
using Microsoft.AspNetCore.Authorization;


// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Advertisment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "advertiser, manager")]
    public class AdvertiserController : ControllerBase
    {
        private readonly IAdvertiserService _advertiserService;
        private readonly IUserService _userService;


        private readonly IMapper _mapper;

        public AdvertiserController(IAdvertiserService advertiserSrvice, IMapper mapper, IUserService userService)
        {
            _advertiserService = advertiserSrvice;
            _mapper = mapper;
            _userService = userService; 
        }

        // GET: api/<AdvertiserController>
        //עובד
        [HttpGet]
        public async Task<List<AdvertiserDTO>> Get()
        {
            var aList = await _advertiserService.GetAllAsync();
            var aDTOlist = new List<AdvertiserDTO>();
            aDTOlist = _mapper.Map<List<AdvertiserDTO>>(aList);
            return aDTOlist;
        }

        // GET api/<AdvertiserController>/id
        //עובד
        [HttpGet("{id}")]
        public async Task<ActionResult> Get(int id)
        {
            var adv =  await _advertiserService.GetByIdAsync(id);
            var a = _mapper.Map<AdvertiserDTO>(adv);
            if (adv == null)
            {
                return NotFound();
            }
            return Ok(a);
        }

        // POST api/<AdvertiserController>
        //עובד
        [HttpPost]
        [AllowAnonymous]
        public async Task<ActionResult> Post([FromBody] AdvertiserPostPutModel newAdvertiser)
        {
            // 1. יצירת המשתמש
            var user = new User { UserName = newAdvertiser.UserName, Password = newAdvertiser.Password, Role = eRole.advertiser };
            var createdUser = await _userService.AddUserAsync(user);

            // 2. מיפוי ל-Advertiser
            var nc = _mapper.Map<Advertiser>(newAdvertiser);

            // 3. במקום להעביר את האובייקט כולו, העבר רק את ה-ID
            nc.UserId = createdUser.Id;
            // במידה ויש שגיאה של "Null", תוודא ש-createdUser מחזיר אובייקט עם ID מלא

            // 4. שמירה
            var adv = await _advertiserService.AddAdverAsync(nc);
            return Ok(adv);
        }

        // PUT api/<AdvertiserController>/id
        //עובד
        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, [FromBody] AdvertiserPostPutModel updateAdvertiser)
        {
            if (id != updateAdvertiser.id)
            {
                return BadRequest("ID in URL does not match ID in body");
            }

            var existingAdver = await _advertiserService.GetByIdAsync(id);
            if (existingAdver == null)
            {
                return NotFound();
            }

            // שימוש במאפר כדי לעדכן את האובייקט הקיים מהמודל שהגיע
            _mapper.Map(updateAdvertiser, existingAdver);

            await _advertiserService.UpdateAdvertiserAsync(id, existingAdver);
            return Ok(existingAdver);
        }
        // DELETE api/<AdvertiserController>/id
        //עובד
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var removeAdvertiser = await _advertiserService.GetByIdAsync(id);
            if (removeAdvertiser == null)
            {
                return NotFound();
            }
            await _advertiserService.DeleteAdvertiserAsync(removeAdvertiser);
            return NoContent();
        }
    }
}
