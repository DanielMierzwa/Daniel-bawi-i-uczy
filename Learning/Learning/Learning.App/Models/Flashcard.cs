using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Learning.App.Models
{
    public class Flashcard
    {
        public string Front { get; set; }
        public string Back { get; set; }

        public Flashcard Copy()
        {
            return new Flashcard() { Back = this.Back, Front = this.Front };
        }
    }
}
