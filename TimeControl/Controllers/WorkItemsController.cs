using Microsoft.AspNetCore.Mvc;
using TimeControl.Model;
using TimeControl.Service;

namespace TimeControl.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WorkItemsController : ControllerBase
    {
        private readonly AzureDevOpsService _azureDevOpsService;

        public WorkItemsController(AzureDevOpsService azureDevOpsService)
        {
            _azureDevOpsService = azureDevOpsService;
        }

        [HttpGet("my-work-items")]
        public async Task<ActionResult<List<WorkItem>>> GetMyWorkItems([FromQuery] string userEmail)
        {
            if (string.IsNullOrEmpty(userEmail))
                return BadRequest("O email do usuário é obrigatório");

            var workItems = await _azureDevOpsService.GetMyWorkItemsAsync(userEmail);
            return Ok(workItems);
        }

        [HttpGet("by-state/{state}")]
        public async Task<ActionResult<List<WorkItem>>> GetWorkItemsByState(string state)
        {
            var workItems = await _azureDevOpsService.GetWorkItemsByStateAsync(state);
            return Ok(workItems);
        }

        [HttpGet("active")]
        public async Task<ActionResult<List<WorkItem>>> GetActiveWorkItems([FromQuery] string userEmail)
        {
            var workItems = await _azureDevOpsService.GetActiveWorkItemsAsync(userEmail);
            return Ok(workItems);
        }

        [HttpPost("active")]
        public async Task<ActionResult<List<WorkItem>>> SetActiveWorkItems([FromQuery] int workItemId)
        {
            var workItems = await _azureDevOpsService.UpdateWorkItemStateAndReturnAsync(workItemId,"Active");
            return Ok(workItems);
        }
    }
}
