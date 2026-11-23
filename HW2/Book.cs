using System;

namespace LibraryApp
{
    public class Book
    {
        public string Title { get; set; }    
        public string Author { get; set; }  
        public int Year { get; set; }         
        public string Genre { get; set; }  

        public override string ToString()
        {
            return $"{Title} | {Author} | {Year} г. | {Genre}";
        }
    }
}