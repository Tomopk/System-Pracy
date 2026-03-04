using System.Collections.Generic;
using System.Threading.Tasks;
using Systempracy.Models;

namespace Systempracy.Services
{
    public interface IRepository
    {
        Task<List<Project>> LoadProjectsAsync();
        Task SaveProjectsAsync(IEnumerable<Project> projects);
    }
}