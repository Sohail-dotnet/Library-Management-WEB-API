using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LibraryManagement.Models;
using LibraryManagement.Services;

namespace LibraryManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MemberController : ControllerBase
    {
        private readonly MemberService _memberService;

        public MemberController(MemberService memberService)
        {
            _memberService = memberService;
        }

        [HttpGet("GetAllMembersData")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<List<Member>> GetAll()
        {

                var res = _memberService.GetAllMembers();
            if(res == null)
            {
                return NotFound("No Members Found");
            }
            return Ok(res);
        }

        [HttpGet("GetDataById/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<Member> GetMember(int id)
        {
            var member = _memberService.GetMemberById(id);
            // BadRequest - 400
            if (id <= 100)
            {
                return BadRequest($"Invalid Member ID {id} Provided. Member IDs should be greater than 100.");
            }
            //NotFound - 404
            if (member == null)
            {
                return NotFound($"No Member Found by Id {id}");
            }
            //Ok - 200
            return Ok(member);
        }

        [HttpPost("Register Member")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]

        public ActionResult<string> RegisterMember(Member member)
        {
            // BadRequest - 400
            if (member == null || string.IsNullOrWhiteSpace(member.Name) || string.IsNullOrWhiteSpace(member.Email))
            {
                return BadRequest("Name and email cannot be empty.");
            }
            var result = _memberService.RegisterMember(member.Name, member.Email);
            // Ok - 200
            return Ok(result);
        }

        [HttpDelete("DeleteMemberById/{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<Member> DeleteMember(int id)
        {
            var member = _memberService.GetMemberById(id);
            // NotFound - 404
            if (member == null)
            {
                return NotFound($"Member Not Found with Id {id}");
            }
            _memberService.DeleteMember(id);
            // NoContent - 204
            return NoContent();
        }
    }
}
