using System;
using System.Collections.Generic;

namespace p413_csharp
{
    abstract class Document
    {
        public string Author { get; set; }

        protected Document(string author)
        {
            Author = author;
        }

        public abstract void Render();
    }

    class TextDocument : Document
    {
        public string Content { get; set; }

        public TextDocument(string author, string content)
            : base(author)
        {
            Content = content;
        }

        public override void Render()
        {
            Console.WriteLine("[Текст] Автор: " + Author);
            Console.WriteLine("Содержимое: " + Content);
        }
    }

    class ImageDocument : Document
    {
        public string Resolution { get; set; }

        public ImageDocument(string author, string resolution)
            : base(author)
        {
            Resolution = resolution;
        }

        public override void Render()
        {
            Console.WriteLine("[Изображение] Автор: " + Author);
            Console.WriteLine("Рендеринг изображения с разрешением " + Resolution);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Рендеринг документов ---\n");
            Console.WriteLine("Начинаю рендеринг...");
            Console.WriteLine("--------------------");

            List<Document> documents = new List<Document>
            {
                new TextDocument(
                    "Лев Толстой",
                    "Все счастливые семьи похожи друг на друга..."
                ),
                new ImageDocument(
                    "Иван Шишкин",
                    "3558x2180"
                ),
                new TextDocument(
                    "Михаил Булгаков",
                    "В белом плаще с кровавым подбоем..."
                )
            };

            foreach (Document doc in documents)
            {
                doc.Render();
                Console.WriteLine("--------------------");
            }
        }
    }
}
