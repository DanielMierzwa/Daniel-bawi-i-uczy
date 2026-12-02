using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Learning.App.Services;
using Learning.App.Views;
using Learning.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Learning.App.ViewModels
{
    public partial class NoteEditorViewModel : ObservableObject
    {
        [ObservableProperty]
        string title;
        [ObservableProperty]
        string content;
        private LearningDbContext _dbContext;
        public NoteEditorViewModel(IDbContextFactory<LearningDbContext> dbContextFactory)
        {
            GetDbContext(dbContextFactory);
        }

        [RelayCommand]
        public async Task Save()
        {
            string? error = await Validate();
            if(!string.IsNullOrEmpty(error))
            {
                await Shell.Current.DisplayAlert("Nie można zapisać", error, "OK");
                return;
            }

            _dbContext.Notes.Add(new Data.Models.Note { Title = title, Content = content, CreatedAt = DateTime.Now, UserId = 1, SubjectId = 1 });
            await _dbContext.SaveChangesAsync();

            await Shell.Current.DisplayAlert("Rejestracja", "Konto zostało utworzone.", "OK");
            await Shell.Current.GoToAsync("///" + nameof(LoginPage));
        }
        public async Task GetDbContext(IDbContextFactory<LearningDbContext> dbContextFactory)
        {
            _dbContext = await dbContextFactory.CreateDbContextAsync();
        }
        public async Task<string> Validate()
        {
            if (string.IsNullOrEmpty(Title))
                return "Notatka musi posiadać tytuł";
            if (string.IsNullOrEmpty(Content))
                return "Notatka nie może być pusta";
            if (await _dbContext.Notes.AnyAsync(note => note.Title == Title))
            {
                return "Notatka z takim tytułem już istnieje";
            }
            return null;
        }
    }
}
