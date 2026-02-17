using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookLibrary11
{
    public class Library
    {
        public static BindingList<Book> books { get; set; } = new BindingList<Book>();
        public static List<Autor> autors = new List<Autor>();
        public static List<Ganre> genres = new List<Ganre>();


        public static void LoadBooks(string pathToBooks) // Сложность O(N)
        {
            if (!File.Exists(pathToBooks))
            {
                throw new ArgumentException("Путь не найден!");
            }

            string[] linesBooks = File.ReadAllLines(pathToBooks);

            /*
             Поскольку в названии книг обычно не ставятся точки))))
            было принято решение сделать разделение через Split по точке, 
            тем самым разделить ID книги и информацию о книге))))
             */

            for (int i = 0; i < linesBooks.Length; i++)
            {
                string[] parts = linesBooks[i].Split('.');
                string[] partsData = parts[1].Split(',');
                string title = partsData[0].Trim();

                #region Проверка на возможность запарсить данные из файла
                if (!int.TryParse(partsData[1].Trim(), out int authorId))
                {
                    throw new ArgumentException("Не удалось запарсить ID автора, при загрузке книг");
                }

                if (!int.TryParse(partsData[2].Trim(), out int genreId))
                {
                    throw new ArgumentException("Не удалось запарсить ID жанра, при загрузке книг");
                }

                if (!bool.TryParse(partsData[3].Trim(), out bool hasDiscount))
                {
                    throw new ArgumentException("Не удалось запарсить наличие скидки, при загрузке книг");
                }

                if (!int .TryParse(parts[0].Trim(), out int id))
                {
                    throw new ArgumentException("Не удалось запарсить ID книги");
                }
                #endregion

                books.Add(new Book(id, title, authorId, genreId, hasDiscount));
            }
        }
    }
}
