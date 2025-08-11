using Core.Repository;
using Core.Repository.Models;
using DotNetPractical.Data.Entity;
using DotNetPractical.Data.Models;

namespace DotNetPractical.Repository.Interfaces
{
    public interface IWorkTaskRepository : IRepository<WorkTask>
    {
        Task<PagedList> GetWorkTasks(Pagination pagination);
    }
}
