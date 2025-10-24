using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Mvc;
using Punkt201025.CQRS.CommandList;

namespace Punkt201025.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PunktController : ControllerBase
    {
       

        [HttpPost("AddApplication/Personal")]
        public async Task<ActionResult> AddApplicationPersonal(int idSpecial, string title)
        {
            var command = new CommandAddGroup
            {
                
            };

            try
            {
                //await mediator.SendAsync(command);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            return Ok();
        }

        [HttpPost("AddApplication/Group")]
        public async Task<ActionResult> AddApplicationGroup(int idSpecial, string title)
        {
            var command = new CommandAddGroup
            {

            };

            try
            {
                //await mediator.SendAsync(command);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            return Ok();
        }


    }
}
