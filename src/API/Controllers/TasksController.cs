using Microsoft.AspNetCore.Mvc;
using TaskFlowAPI.src.Application.DTOs;
using TaskFlowAPI.src.Application.Services;

namespace TaskFlowAPI.src.API.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/tasks")]
    [ApiVersion("1.0")]
    public class TasksController : ControllerBase
    {
        private readonly TaskService _service;
        public TasksController(TaskService service) { _service = service; }

        /// <summary>
        /// Retorna todas as tarefas
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var tasks = await _service.GetAllTasksAsync();
            return new OkObjectResult(tasks);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTaskDto dto)
        {
            var createdTask = await _service.CreateTaskAsync(dto.Title, dto.Description);
            return Ok(createdTask);
        }
    }

    [ApiController]
    [Route("api/v{version:apiVersion}/tasks")]
    [ApiVersion("2.0")]
    public class TasksV2Controller : ControllerBase
    {
        private readonly TaskService _service;
        public TasksV2Controller(TaskService service) { _service = service; }
        /// <summary>
        /// Retorna todas as tarefas v2
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var tasks = await _service.GetAllTasksAsync();
            return new OkObjectResult(tasks);
        }
    }
}
