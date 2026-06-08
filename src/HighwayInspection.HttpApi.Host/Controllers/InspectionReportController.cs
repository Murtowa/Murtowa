using HighwayInspection.Application.Subdomain.QualityInspection;
using HighwayInspection.Application.Subdomain.QualityInspection.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace HighwayInspection.HttpApi.Host.Controllers;

/// <summary>
/// 检验报告控制器
/// </summary>
[ApiController]
[Route("api/inspection-report")]
public class InspectionReportController : ControllerBase
{
    private readonly IInspectionReportAppService _appService;
    private readonly ILogger<InspectionReportController> _logger;

    public InspectionReportController(IInspectionReportAppService appService, ILogger<InspectionReportController> logger)
    {
        _appService = appService;
        _logger = logger;
    }

    /// <summary>
    /// 获取报告列表
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<InspectionReportDto>>> GetList()
    {
        try
        {
            var result = await _appService.GetListAsync();
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取报告列表失败");
            return StatusCode(500, new { error = ex.Message, detail = ex.InnerException?.Message });
        }
    }

    /// <summary>
    /// 创建检验报告
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<InspectionReportDto>> Create([FromBody] CreateInspectionReportDto input)
    {
        try
        {
            _logger.LogInformation("收到创建请求: {@Input}", input);
            var result = await _appService.CreateAsync(input);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "创建检验报告失败");
            return StatusCode(500, new { error = ex.Message, detail = ex.InnerException?.Message });
        }
    }

    /// <summary>
    /// 获取检验报告
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<InspectionReportDto>> GetById(long id)
    {
        try
        {
            var result = await _appService.GetByIdAsync(id);
            if (result == null)
                return NotFound();

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取检验报告失败");
            return StatusCode(500, new { error = ex.Message, detail = ex.InnerException?.Message });
        }
    }

    /// <summary>
    /// 更新检验报告
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<InspectionReportDto>> Update(long id, [FromBody] CreateInspectionReportDto input)
    {
        try
        {
            var result = await _appService.UpdateAsync(id, input);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "更新检验报告失败");
            return StatusCode(500, new { error = ex.Message, detail = ex.InnerException?.Message });
        }
    }

    /// <summary>
    /// 删除检验报告
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(long id)
    {
        try
        {
            await _appService.DeleteAsync(id);
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "删除检验报告失败");
            return StatusCode(500, new { error = ex.Message, detail = ex.InnerException?.Message });
        }
    }
}
