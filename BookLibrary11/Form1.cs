using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BookLibrary11
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void Form1_Load(object sender, EventArgs e)
        {
            var baseDir = AppDomain.CurrentDomain.BaseDirectory;
            var filesDir = Path.Combine(baseDir, "Files");
            Library.LoadBooks("C:\\Users\\User\\source\\repos\\BookLibrary11\\BookLibrary11\\Files\\Books.txt");

            dataGridView1.DataSource = Library.books;
            
            /*try
            {
                Library.LoadBooks(Path.Combine(filesDir, "Books.txt"));
                Library.LoadGenres(Path.Combine(filesDir, "Genres.txt"));
                Library.LoadAuthors(Path.Combine(filesDir, "Authors.txt"));
                MainGrid.DataSource = Library.books;

            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
            }*/
        }

        

        private void Form1_Load_1(object sender, EventArgs e)
        {
            var baseDir = AppDomain.CurrentDomain.BaseDirectory;
            var filesDir = Path.Combine(baseDir, "Files");
            Library.LoadBooks("C:\\Users\\User\\source\\repos\\BookLibrary11\\BookLibrary11\\Files\\Books.txt");

            dataGridView1.DataSource = Library.books;
        }
    }
}
