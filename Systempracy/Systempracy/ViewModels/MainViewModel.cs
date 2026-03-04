using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using Systempracy.Models;
using Systempracy.Services;

namespace Systempracy.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly IRepository _repository;
        public ObservableCollection<Project> Projects { get; } = new ObservableCollection<Project>();

        private Project? _selectedProject;
        public Project? SelectedProject
        {
            get => _selectedProject;
            set { _selectedProject = value; OnPropertyChanged(nameof(SelectedProject)); }
        }

        public RelayCommand NewProjectCommand { get; }
        public RelayCommand SaveCommand { get; }
        public RelayCommand ChangeStageCommand { get; }
        public RelayCommand AddCommentCommand { get; }

        public string NewProjectName { get; set; } = "Nowy projekt";
        public string NewCommentText { get; set; } = string.Empty;

        // Example current user (in real app use auth)
        public User CurrentUser { get; } = new User { Name = "Jan Kowalski", Role = Role.Manager };

        public MainViewModel(IRepository repository)
        {
            _repository = repository;

            NewProjectCommand = new RelayCommand(_ => CreateProject());
            SaveCommand = new RelayCommand(async _ => await SaveAsync());
            ChangeStageCommand = new RelayCommand(p => ChangeStage(p));
            AddCommentCommand = new RelayCommand(_ => AddComment());
        }

        private void CreateProject()
        {
            var p = new Project
            {
                Name = NewProjectName,
                Description = string.Empty
            };
            p.History.Add(new ChangeHistoryEntry
            {
                AuthorId = CurrentUser.Id,
                AuthorName = CurrentUser.Name,
                FieldChanged = "Create",
                OldValue = string.Empty,
                NewValue = p.Name
            });
            Projects.Add(p);
            SelectedProject = p;
        }

        private void ChangeStage(object? parameter)
        {
            if (SelectedProject == null || parameter == null) return;
            if (Enum.TryParse<Stage>(parameter.ToString(), out var newStage))
            {
                SelectedProject.ChangeStage(newStage, CurrentUser.Id, CurrentUser.Name);
                OnPropertyChanged(nameof(SelectedProject));
            }
        }

        private void AddComment()
        {
            if (SelectedProject == null || string.IsNullOrWhiteSpace(NewCommentText)) return;
            var c = new Comment
            {
                AuthorId = CurrentUser.Id,
                AuthorName = CurrentUser.Name,
                Text = NewCommentText,
                Timestamp = DateTime.UtcNow
            };
            SelectedProject.AddComment(c);
            NewCommentText = string.Empty;
            OnPropertyChanged(nameof(NewCommentText));
            OnPropertyChanged(nameof(SelectedProject));
        }

        public async Task LoadAsync()
        {
            var loaded = await _repository.LoadProjectsAsync();
            Projects.Clear();
            foreach (var p in loaded) Projects.Add(p);
            SelectedProject = Projects.FirstOrDefault();
        }

        public async Task SaveAsync()
        {
            await _repository.SaveProjectsAsync(Projects);
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}