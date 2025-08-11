using Core.Repository;
using Core.Repository.Models;
using DotNetPractical.Data.Entity;
using DotNetPractical.Data.Models;
using DotNetPractical.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace DotNetPractical.Repository.Repositories
{
    public class WorkTaskRepository : Repository<WorkTask>, IWorkTaskRepository
    {
        public WorkTaskRepository(DotNetPracticalDbContext dbContext) : base(dbContext)
        {
        }

        private DotNetPracticalDbContext DotNetPracticalDbContext
        {
            get { return _dbContext as DotNetPracticalDbContext; }
        }

        public async Task<PagedList> GetWorkTasks(Pagination pagination)
        {
            string? titleSearchText = IsPropertyExist(pagination.Filters, "Title") ? pagination.Filters?.Title : null;

            IRepository<WorkTaskModel> repositoryModel = new Repository<WorkTaskModel>(DotNetPracticalDbContext);

            var query = (from t in DotNetPracticalDbContext.WorkTasks
                         where (string.IsNullOrEmpty(titleSearchText) || (t.Title.Contains(titleSearchText)))
                         select new WorkTaskModel()
                         {
                             Id = t.Id,
                             Title = t.Title,
                             Description = t.Description,
                             DueDate = t.DueDate,
                             IsCompleted = t.IsCompleted,
                         });

            return await repositoryModel.GetPagedReponseAsync(pagination, null, query);
        }
    }
}
