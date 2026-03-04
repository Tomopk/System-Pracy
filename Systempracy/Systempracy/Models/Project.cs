using System;
using System.Collections.Generic;

namespace Systempracy.Models
{
    public class Project
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public Stage Stage { get; set; } = Stage.Backlog;

        public List<Assignment> Assignments { get; set; } = new List<Assignment>();
        public List<Comment> Comments { get; set; } = new List<Comment>();
        public List<ChangeHistoryEntry> History { get; set; } = new List<ChangeHistoryEntry>();

        public void AddComment(Comment comment)
        {
            Comments.Add(comment);
            History.Add(new ChangeHistoryEntry
            {
                AuthorId = comment.AuthorId,
                AuthorName = comment.AuthorName,
                FieldChanged = "Comment",
                OldValue = string.Empty,
                NewValue = comment.Text
            });
        }

        public void ChangeStage(Stage newStage, Guid authorId, string authorName)
        {
            var old = Stage;
            Stage = newStage;
            History.Add(new ChangeHistoryEntry
            {
                AuthorId = authorId,
                AuthorName = authorName,
                FieldChanged = "Stage",
                OldValue = old.ToString(),
                NewValue = newStage.ToString()
            });
        }

        public void AssignUser(Assignment assignment)
        {
            Assignments.Add(assignment);
            History.Add(new ChangeHistoryEntry
            {
                AuthorId = Guid.Empty,
                AuthorName = "system",
                FieldChanged = "Assignment",
                OldValue = string.Empty,
                NewValue = $"{assignment.UserName}:{assignment.Role}"
            });
        }
    }
}