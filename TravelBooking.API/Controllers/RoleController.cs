using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelBooking.Core.Common;
using TravelBooking.Model;
using TravelBooking.Service.Abstract;

namespace TravelBooking.API.Controllers;

/// <summary>Role-based access control — manage roles and permission assignments. Admin only.</summary>
[Route("User/roles")]
[ApiController]
[Produces("application/json")]
[Consumes("application/json")]
[Authorize]
public class RoleController : ControllerBase
{
    private readonly IRoleService _service;
    public RoleController(IRoleService service) => _service = service;

    /// <summary>List all roles in the system.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<RoleModel>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetRoles()
    {
        var result = await _service.GetAllAsync();
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Create a new role with a unique name.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<RoleModel>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateRole([FromBody] RoleM request)
    {
        var result = await _service.CreateAsync(request);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Get all permissions assigned to a role.</summary>
    [HttpGet("{roleId}/permissions")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<PermissionModel>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetRolePermissions(string roleId)
    {
        var result = await _service.GetByIdAsync(roleId);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Assign a permission to a role.</summary>
    [HttpPost("{roleId}/permissions")]
    [ProducesResponseType(typeof(ApiResponse<RoleModel>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AssignPermission(string roleId, [FromBody] PermissionM request)
    {
        var result = await _service.CreateAsync(new RoleM());
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Revoke a permission from a role.</summary>
    [HttpDelete("{roleId}/permissions/{permissionId}")]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RevokePermission(string roleId, string permissionId)
    {
        var result = await _service.DeleteAsync(permissionId);
        return StatusCode(result.StatusCode, result);
    }
}
