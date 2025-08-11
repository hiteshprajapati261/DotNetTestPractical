using Core.Repository.Models;
using DotNetPractical.Data.Entity;
using DotNetPractical.Data.Models;
using DotNetPractical.Repository.Interfaces;
using DotNetPractical.Services.Interfaces;
using DotNetPractical.Shared;
using Microsoft.AspNetCore.Http;

namespace DotNetPractical.Services.Services
{
    public class WorkTaskService : IWorkTaskService
    {
        private readonly IWorkTaskRepository _workTaskRepository;
        public WorkTaskService(
            IWorkTaskRepository workTaskRepository
        )
        {
            _workTaskRepository = workTaskRepository;
        }

        public async Task<ResponseModel> GetWorkTasks(Pagination pagination)
        {
            return new ResponseModel
            {
                Success = true,
                StatusCode = StatusCodes.Status200OK,
                Data = await _workTaskRepository.GetWorkTasks(pagination)
            };
        }

        public async Task<ResponseModel> GetWorkTaskById(int workTaskId)
        {
            var result = await _workTaskRepository.GetByIdAsync(workTaskId);
            if (result != null)
            {
                return new ResponseModel { Success = true, StatusCode = StatusCodes.Status200OK, Data = result, Message = CustomMessages.WotkTaskNotFound };
            }
            else
            {
                return new ResponseModel { Success = false, StatusCode = StatusCodes.Status404NotFound, Message = CustomMessages.WotkTaskNotFound };
            }
        }

        public async Task<ResponseModel> SaveWorkTask(WorkTask entity)
        {
            var existEntity = await GetWorkTaskById(entity.Id);
            if (existEntity.Success)
            {
                return new ResponseModel
                {
                    Success = false,
                    StatusCode = StatusCodes.Status409Conflict,
                    Message = CustomMessages.WotkTaskAlreadyExist,
                };
            }

            await _workTaskRepository.AddAsync(entity);
            var result = await _workTaskRepository.SaveAsync();

            if (result > 0)
            {
                return new ResponseModel
                {
                    Success = true,
                    StatusCode = StatusCodes.Status200OK,
                    Message = CustomMessages.WotkTaskSaved,
                    Data = entity
                };
            }
            return new ResponseModel { Success = false, StatusCode = StatusCodes.Status500InternalServerError, Message = CustomMessages.WotkTaskNotSaved };
        }

        public async Task<ResponseModel> UpdateWorkTask(WorkTask updateEntity)
        {
            var entityResult = await GetWorkTaskById(updateEntity.Id);
            if (!entityResult.Success) { return entityResult; }
            var entity = entityResult.Data as WorkTask;
            if (entity != null)
            {
                entity.Title = updateEntity.Title;
                entity.Description = updateEntity.Description;
                entity.IsCompleted = updateEntity.IsCompleted;
                entity.DueDate = updateEntity.DueDate;
                var result = await _workTaskRepository.SaveAsync();
                if (result > 0)
                {
                    return new ResponseModel
                    {
                        Success = true,
                        StatusCode = StatusCodes.Status200OK,
                        Message = CustomMessages.WotkTaskUpdated,
                        Data = entity
                    };
                }
            }
            return new ResponseModel { Success = false, StatusCode = StatusCodes.Status500InternalServerError, Message = CustomMessages.WotkTaskNotUpdated };
        }

        public async Task<ResponseModel> DeleteWorkTask(WorkTask entity)
        {
            if (entity != null)
            {
                _workTaskRepository.Delete(entity);
                var result = await _workTaskRepository.SaveAsync();

                if (result > 0)
                {
                    return new ResponseModel
                    {
                        Success = true,
                        StatusCode = StatusCodes.Status200OK,
                        Message = CustomMessages.WotkTaskDeleted,
                    };
                }
            }
            return new ResponseModel { Success = false, StatusCode = StatusCodes.Status500InternalServerError, Message = CustomMessages.WotkTaskNotDeleted };
        }

        public async Task<ResponseModel> DeleteWorkTaskById(int workTaskId)
        {
            var entityResult = await GetWorkTaskById(workTaskId);
            if (!entityResult.Success) { return entityResult; }
            var entity = entityResult.Data as WorkTask;            
            if (entity != null)
            {
                _workTaskRepository.Delete(entity);
                var result = await _workTaskRepository.SaveAsync();

                if (result > 0)
                {
                    return new ResponseModel
                    {
                        Success = true,
                        StatusCode = StatusCodes.Status200OK,
                        Message = CustomMessages.WotkTaskDeleted,
                    };
                }
            }
            return new ResponseModel { Success = false, StatusCode = StatusCodes.Status500InternalServerError, Message = CustomMessages.WotkTaskNotDeleted };
        }
    }
}
