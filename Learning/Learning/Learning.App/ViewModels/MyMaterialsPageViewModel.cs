using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Learning.App.Models;
using Learning.App.Views;
using System.Collections.ObjectModel;

namespace Learning.App.ViewModels
{
    public partial class MyMaterialsPageViewModel : ObservableObject
    {
        private readonly MainViewModel main;
        private readonly QuizEditorViewModel quizEditor;
        private readonly FlashcardEditorViewModel flashcardEditor;

        public ObservableCollection<AbstractMaterial> Materials => main.Materials;

        public MyMaterialsPageViewModel(MainViewModel main, QuizEditorViewModel quizEditor, FlashcardEditorViewModel flashcardEditor)
        {
            this.main = main;
            this.quizEditor = quizEditor;
            this.flashcardEditor = flashcardEditor;
        }

        [RelayCommand]
        private async Task OnHome()
        {
            await Shell.Current.GoToAsync("///" + nameof(MainPage));
        }

        [RelayCommand]
        private async Task Account()
        {
            await Shell.Current.GoToAsync("///"+nameof(AccountPage));
        }

        [RelayCommand]
        private async Task OnSearch()
        {

        }
.
        [RelayCommand]
        private async Task EditMaterial(AbstractMaterial material)
        {
            main.EditedMaterial = material;

            if (material is QuizMaterial quiz)
            {
                quizEditor.Load(quiz);
                await Shell.Current.GoToAsync("///" + nameof(QuizEditorPage));
            }
            else if (material is FlashcardsMaterial flashcards)
            {
                flashcardEditor.Load(flashcards);
                await Shell.Current.GoToAsync("///" + nameof(FlashcardEditorPage));
            }
        }

        [RelayCommand]
        private async Task Editflashcard() 
        {
            main.EditedMaterial = null;
            flashcardEditor.Load(null);
            await Shell.Current.GoToAsync("///" + nameof(FlashcardEditorPage));
        }
        [RelayCommand]
        private async Task Editquiz()
        {
            main.EditedMaterial = null;
            quizEditor.Load(null);
            await Shell.Current.GoToAsync("///" + nameof(QuizEditorPage));
        }


    }
}