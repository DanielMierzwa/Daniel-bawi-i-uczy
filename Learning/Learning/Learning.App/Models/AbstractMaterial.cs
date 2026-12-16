using Learning.App.Models.Exceptions;
using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Learning.App.Models
{
    public abstract class AbstractMaterial : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected int id;

        private bool isPublic;
        public bool IsPublic
        {
            get => isPublic;
            protected set { isPublic = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsPublic))); }
        }

        public string CreatorLogin { get; protected set; }

        private string title;
        public string Title
        {
            get => title;
            protected set { title = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Title))); }
        }
        public DateTime CreationData { get; protected set; }
        public List<int> CategoriesId { get; protected set; }

        public AbstractMaterial(int id, bool isPublic, string creatorLogin, string title, List<int> categoriesId)
        {
            this.id = id;
            IsPublic = isPublic;
            CreatorLogin = creatorLogin;
            Title = title;
            CreationData = DateTime.Now;
            CategoriesId = categoriesId;
        }

        public abstract string TypeName { get; } // nazwa typu do wyświetlania na liście

        public abstract void Delete();// to jest tutaj tylko dlatego że mieliśmy to w diagramie klas
        public void SetTitle(string title)
        {
            Title = title;
        }

        public void SetVisibility(bool isPublic)
        {
            IsPublic = isPublic;
        }

        public void AddCategoryId(int categoryId)
        {
            if (!CategoriesId.Contains(categoryId))
                CategoriesId.Add(categoryId);
            else
                throw new DoubledCategoryException(categoryId, Title);
        }
        public void ResetCategories()
        {
            CategoriesId = new List<int>();
        }
    }
}
