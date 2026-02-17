using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookLibrary11
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int Author { get; set; }
        public int Genre { get; set; }
        public bool HasDiscount { get; set; }

        public Book(int id, string title, int author, int genre, bool hasDiscount)
        {
            Id = id;
            Title = title;
            Author = author;
            Genre = genre;
            HasDiscount = hasDiscount;
        }
    }
    
}
