using FourCarInterlock.Web.Models;
using FourCarInterlock.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace FourCarInterlock.Web.Controllers
{
    /// <summary>
    /// 四车联锁 API 控制器
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class InterlockApiController : ControllerBase
    {
        private readonly IInterlockMonitorService _monitorService;
        private readonly ILogger<InterlockApiController> _logger;

        public InterlockApiController(
            IInterlockMonitorService monitorService,
            ILogger<InterlockApiController> logger)
        {
            _monitorService = monitorService;
            _logger = logger;
        }

        /// <summary>
        /// 获取系统状态
        /// </summary>
        [HttpGet("status")]
        public IActionResult GetSystemStatus()
        {
            return Ok(new
            {
                IsRunning = _monitorService.IsRunning,
                Timestamp = DateTime.Now,
                Version = "1.0.0"
            });
        }

        /// <summary>
        /// 获取指定炉区的联锁状态
        /// </summary>
        [HttpGet("status/{areaNumber}")]
        public async Task<IActionResult> GetInterlockStatus(int areaNumber)
        {
            var status = await _monitorService.GetInterlockStatusAsync(areaNumber);
            return Ok(status);
        }

        /// <summary>
        /// 获取所有车辆位置
        /// </summary>
        [HttpGet("vehicles/positions")]
        public async Task<IActionResult> GetAllVehiclePositions()
        {
            var positions = await _monitorService.GetAllVehiclePositionsAsync();
            return Ok(positions);
        }

        /// <summary>
        /// 获取指定车辆位置
        /// </summary>
        [HttpGet("vehicles/{vehicleCode}/position")]
        public async Task<IActionResult> GetVehiclePosition(string vehicleCode)
        {
            var positions = await _monitorService.GetAllVehiclePositionsAsync();
            var position = positions.FirstOrDefault(p => p.VehicleCode.Equals(vehicleCode, StringComparison.OrdinalIgnoreCase));
            
            if (position == null)
            {
                return NotFound($"未找到车辆: {vehicleCode}");
            }
            
            return Ok(position);
        }

        /// <summary>
        /// 发送车辆控制命令
        /// </summary>
        [HttpPost("vehicles/{vehicleCode}/command")]
        public async Task<IActionResult> SendVehicleCommand(string vehicleCode, [FromBody] VehicleCommand command)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var success = await _monitorService.SendVehicleCommandAsync(vehicleCode, command);
                
                if (success)
                {
                    _logger.LogInformation("成功向车辆 {VehicleCode} 发送命令: {CommandType}", 
                        vehicleCode, command.CommandType);
                    return Ok(new { Success = true, Message = "命令已发送" });
                }
                else
                {
                    return StatusCode(500, new { Success = false, Message = "命令发送失败" });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "发送车辆命令时发生异常");
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }

        /// <summary>
        /// 触发紧急停止
        /// </summary>
        [HttpPost("emergencystop")]
        public async Task<IActionResult> TriggerEmergencyStop()
        {
            try
            {
                var success = await _monitorService.TriggerEmergencyStopAsync();
                
                if (success)
                {
                    _logger.LogCritical("用户 {User} 触发了紧急停止", User.Identity?.Name);
                    return Ok(new { Success = true, Message = "紧急停止已触发" });
                }
                else
                {
                    return StatusCode(500, new { Success = false, Message = "紧急停止触发失败" });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "触发紧急停止时发生异常");
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }

        /// <summary>
        /// 启动系统
        /// </summary>
        [HttpPost("start")]
        public async Task<IActionResult> StartSystem()
        {
            if (_monitorService.IsRunning)
            {
                return BadRequest(new { Success = false, Message = "系统已经在运行中" });
            }

            try
            {
                await _monitorService.StartAsync();
                _logger.LogInformation("用户 {User} 启动了系统", User.Identity?.Name);
                return Ok(new { Success = true, Message = "系统已启动" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "启动系统时发生异常");
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }

        /// <summary>
        /// 停止系统
        /// </summary>
        [HttpPost("stop")]
        public async Task<IActionResult> StopSystem()
        {
            if (!_monitorService.IsRunning)
            {
                return BadRequest(new { Success = false, Message = "系统已经停止" });
            }

            try
            {
                await _monitorService.StopAsync();
                _logger.LogInformation("用户 {User} 停止了系统", User.Identity?.Name);
                return Ok(new { Success = true, Message = "系统已停止" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "停止系统时发生异常");
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }
    }
}
