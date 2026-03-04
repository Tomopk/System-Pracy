using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Systempracy.Models;

namespace Systempracy.Services
{
    public class JsonRepository : IRepository
    {
        private readonly string _filePath;

        public JsonRepository(string filePath)
        {
            _filePath = filePath;
        }

        private JsonSerializerOptions Options => new JsonSerializerOptions
        {
            WriteIndented = true,
            Converters = { new JsonStringEnumConverter() }
        };

        public async Task<List<Project>> LoadProjectsAsync()
        {
            if (!File.Exists(_filePath))
                return new List<Project>();

            using var stream = File.OpenRead(_filePath);
            return await JsonSerializer.DeserializeAsync<List<Project>>(stream, Options)
                ?? new List<Project>();
        }

        public async Task SaveProjectsAsync(IEnumerable<Project> projects)
        {
            using var stream = File.Create(_filePath);
            await JsonSerializer.SerializeAsync(stream, projects, Options);
        }
    }
}