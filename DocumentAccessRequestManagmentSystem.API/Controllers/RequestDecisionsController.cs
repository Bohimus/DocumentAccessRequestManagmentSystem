using DocumentAccessRequestManagmentSystem.Application.Common.Interfaces.RequestDecision;
using Microsoft.AspNetCore.Mvc;

namespace DocumentAccessRequestManagmentSystem.API.Controllers;

[ApiController]
[Route("[controller]")]
public class RequestDecisionsController : ControllerBase
{
    private readonly IRequestDecisionService _requestDecisionService;

    public RequestDecisionsController(IRequestDecisionService requestDecisionService)
    {
        _requestDecisionService = requestDecisionService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAccessRequests()
    {
        var requestDecisions = await _requestDecisionService.GetRequestDecisions();
        return Ok(requestDecisions);
    }
}
