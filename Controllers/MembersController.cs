using Microsoft.AspNetCore.Mvc;
using WebApplication1_Microsoft_club.Models;

namespace WebApplication1_Microsoft_club.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MembersController : ControllerBase
    {
        private static List<Member> members = new List<Member>
        {
            new Member { Id = 1, Name = "Ahmed", Email = "ahmed@gmail.com" },
            new Member { Id = 2, Name = "Sara", Email = "sara@gmail.com" }
        };

        [HttpGet]
        public ActionResult<List<Member>> GetMembers()
        {
            return Ok(members);
        }

        [HttpGet("{id}")]
        public ActionResult<Member> GetMember(int id)
        {
            var member = members.FirstOrDefault(m => m.Id == id);

            if (member == null)
                return NotFound();

            return Ok(member);
        }

        [HttpPost]
        public ActionResult<Member> AddMember(Member member)
        {
            member.Id = members.Count + 1;
            members.Add(member);

            return Ok(member);
        }
    }
}