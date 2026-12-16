using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Learning.Data;
using Microsoft.EntityFrameworkCore;

namespace Learning.App.ViewModels
{
    public class NotesViewModel: ObservableObject
    {
        public ObservableCollection<string> NotesTitles { get; set; } = new();

        public NotesViewModel(IDbContextFactory<LearningDbContext> dbContextFactory)
        {
            var db=dbContextFactory.CreateDbContext();
            foreach (var note in db.Notes)
            {
                NotesTitles.Add(note.Title);
            }
        }
    }
}
