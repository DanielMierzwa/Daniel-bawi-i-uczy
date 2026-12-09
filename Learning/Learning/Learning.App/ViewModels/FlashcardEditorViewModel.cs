using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Text.Json;
using Learning.App.Models;
using Learning.App.ViewModels;
using Learning.App.Views;
using System.Collections.Generic;

public partial class FlashcardEditorViewModel : ObservableObject
{
    private readonly MainViewModel main;
    private bool _isInternalUpdate = false;

    [ObservableProperty]
    private List<Flashcard> flashcards;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CurrentCardIndex))]
    private int currentIndex = 0;

    [ObservableProperty]
    private string frontValue = string.Empty;

    [ObservableProperty]
    private string backValue = string.Empty;

    public string CurrentCardIndex => Flashcards?.Count > 0 ? $"{CurrentIndex + 1} / {Flashcards.Count}" : "0 / 0";

    public FlashcardEditorViewModel(MainViewModel main, List<Flashcard>? existingCards = null)
    {
        this.main = main;
        Flashcards = existingCards ?? new List<Flashcard>();
        if (Flashcards.Count == 0)
        {
            Flashcards.Add(new Flashcard());
        }
        LoadCardData();
    }

    // Ładuje do edytora fiszki istniejącego zestawu (null = pusty edytor dla nowego zestawu).
    // Pracujemy na kopiach, więc oryginał zmieni się dopiero po zatwierdzeniu zapisu.
    private FlashcardsMaterial? loadedFor;

    // Wywoływane przy pokazaniu strony: jeśli edytor pokazuje dane innego materiału niż edytowany, ładuje właściwy.
    public void Sync()
    {
        var wanted = main.EditedMaterial as FlashcardsMaterial;
        if (wanted != loadedFor)
            Load(wanted);
    }

    public void Load(FlashcardsMaterial? material)
    {
        loadedFor = material;
        var cards = new List<Flashcard>();
        if (material != null)
        {
            for (int i = 0; i < material.GetFlashcardCount(); i++)
                cards.Add(material.GetFlashcardFromIndex(i).Copy());
        }
        if (cards.Count == 0)
            cards.Add(new Flashcard());

        Flashcards = cards;
        CurrentIndex = 0;
        LoadCardData();
    }

    partial void OnFrontValueChanged(string value)
    {
        if (!_isInternalUpdate && Flashcards.Count > 0 && CurrentIndex >= 0 && CurrentIndex < Flashcards.Count)
        {
            Flashcards[CurrentIndex].Front = value;
        }
    }

    partial void OnBackValueChanged(string value)
    {
        if (!_isInternalUpdate && Flashcards.Count > 0 && CurrentIndex >= 0 && CurrentIndex < Flashcards.Count)
        {
            Flashcards[CurrentIndex].Back = value;
        }
    }

    private void LoadCardData()
    {
        _isInternalUpdate = true;
        if (Flashcards.Count > 0 && CurrentIndex >= 0 && CurrentIndex < Flashcards.Count)
        {
            FrontValue = Flashcards[CurrentIndex].Front ?? string.Empty;
            BackValue = Flashcards[CurrentIndex].Back ?? string.Empty;
        }
        _isInternalUpdate = false;
        OnPropertyChanged(nameof(CurrentCardIndex));
    }

    [RelayCommand]
    private void NextButton()
    {
        if (CurrentIndex < Flashcards.Count - 1)
        {
            CurrentIndex++;
            LoadCardData();
        }
    }

    [RelayCommand]
    private void BackButton()
    {
        if (CurrentIndex > 0)
        {
            CurrentIndex--;
            LoadCardData();
        }
    }

    [RelayCommand]
    private void AddCard()
    {
        Flashcards.Add(new Flashcard { Front = "", Back = "" });
        CurrentIndex = Flashcards.Count - 1;
        LoadCardData();
    }

    [RelayCommand]
    private void DeleteCard()
    {
        if (Flashcards.Count > 1)
        {
            Flashcards.RemoveAt(CurrentIndex);
            if (CurrentIndex >= Flashcards.Count)
            {
                CurrentIndex = Flashcards.Count - 1;
            }
            LoadCardData();
        }
        else
        {
            Flashcards[0].Front = string.Empty;
            Flashcards[0].Back = string.Empty;
            LoadCardData();
        }
    }

    [RelayCommand]
    private async Task SaveCards()
    {
        // Waliduj fiszki przed przejściem
        if (Flashcards == null || Flashcards.Count == 0)
        {
            await Application.Current!.MainPage!.DisplayAlert("Błąd", "Brak fiszek do zapisania!", "OK");
            return;
        }

        // Sprawdź czy wszystkie fiszki mają front i back
        foreach (var card in Flashcards)
        {
            if (string.IsNullOrWhiteSpace(card.Front) || string.IsNullOrWhiteSpace(card.Back))
            {
                await Application.Current!.MainPage!.DisplayAlert("Błąd", "Wszystkie fiszki muszą mieć front i back", "OK");
                return;
            }
        }

        // Serializuj fiszki do JSON
        var flashcardsJson = System.Text.Json.JsonSerializer.Serialize(Flashcards);
        var queryParameter = $"materialType=flashcard&flashcards={Uri.EscapeDataString(flashcardsJson)}";

        await Shell.Current.GoToAsync($"MaterialSavePage?{queryParameter}");
    }

    [RelayCommand]
    private async Task ExitEditor()
    {

        bool answer = await Application.Current!.MainPage!.DisplayAlert(
            "Niezapisane zmiany",
            "Czy na pewno chcesz wyjść? Niezapisane zmiany zostaną utracone.",
            "Tak",
            "Nie");
        if (answer)
        {
            if (main.EditedMaterial != null)
            {
                // edycja istniejącego materiału - wracamy do listy materiałów
                main.EditedMaterial = null;
                await Shell.Current.GoToAsync("///" + nameof(MyMaterialsPage));
            }
            else
            {
                await Shell.Current.GoToAsync("..");
            }
        }
    }
}