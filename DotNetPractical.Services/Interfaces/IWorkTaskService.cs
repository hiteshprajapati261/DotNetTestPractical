using Core.Repository.Models;
using DotNetPractical.Data.Entity;
using DotNetPractical.Data.Models;

namespace DotNetPractical.Services.Interfaces
{
    public interface IWorkTaskService
    {
        Task<ResponseModel> GetWorkTasks(Pagination pagination);
        Task<ResponseModel> GetWorkTaskById(int workTaskId);
        Task<ResponseModel> SaveWorkTask(WorkTask entity);
        Task<ResponseModel> UpdateWorkTask(WorkTask updateEntity);
        Task<ResponseModel> DeleteWorkTask(WorkTask entity);
        Task<ResponseModel> DeleteWorkTaskById(int workTaskId);
    }
}
