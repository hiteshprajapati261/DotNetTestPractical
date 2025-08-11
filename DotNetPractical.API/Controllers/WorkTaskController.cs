using System.Dynamic;
using Core.Repository.Models;
using DotNetPractical.Data.Entity;
using DotNetPractical.Data.Models;
using DotNetPractical.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DotNetPractical.API.Controllers
{
    [Route("api/tasks")]
    public class WorkTaskController : BaseController
    {
        private readonly ILogger<WorkTaskController> _logger;
        private readonly IWorkTaskService _workTaskService;

        public WorkTaskController(ILogger<WorkTaskController> logger
            , IWorkTaskService workTaskService)
        {
            _logger = logger;
            _workTaskService = workTaskService;
        }

        /// <summary>
        /// Get all tasks
        /// </summary>
        /// <returns>Object of task</returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(WorkTaskModel))]
        public async Task<IActionResult> GetWorkTasks([FromQuery] FilterModel filterModel)
        {
            Pagination pagination = new()
            {
                PageNumber = filterModel.PageNumber,
                PageSize = filterModel.PageSize,
                SortOrderColumn = filterModel.SortOrderColumn,
                SortOrderBy = filterModel.SortOrderBy
            };

            dynamic dynamicObject = new ExpandoObject();
            dynamicObject.Title = filterModel.SearchText;
            pagination.Filters = dynamicObject;

            ResponseModel response = await _workTaskService.GetWorkTasks(pagination);
                        
            return GetResult(response);
        }

        /// <summary>
        /// Get task by id
        /// </summary>
        /// <param name="id">Id</param>
        /// <returns>Object of task</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(WorkTaskModel))]
        public async Task<IActionResult> GetWorkTaskById(int id)
        {
            ResponseModel response = await _workTaskService.GetWorkTaskById(id);
            return GetResult(response);
        }

        /// <summary>
        /// Save task
        /// </summary>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(WorkTask))]
        public async Task<IActionResult> SaveWorkTask(WorkTask model)
        {
            ResponseModel response = await _workTaskService.SaveWorkTask(model);
            return GetResult(response);
        }

        /// <summary>
        /// Update task
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(string))]
        public async Task<IActionResult> UpdateWorkTask(int id, WorkTask updatedModel)
        {
            updatedModel.Id = id;
            ResponseModel response = await _workTaskService.UpdateWorkTask(updatedModel);
            return GetResult(response);
        }

        /// <summary>
        /// Delete task
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(string))]
        public async Task<IActionResult> DeleteWorkTask(int id)
        {
            ResponseModel response = await _workTaskService.DeleteWorkTaskById(id);
            return GetResult(response);
        }
    }
}
