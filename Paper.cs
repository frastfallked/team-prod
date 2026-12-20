using System;

namespace ResearchTeamApp
{
    public class Paper
    {
        public string Title { get; set; }
        public Person Author { get; set; }
        public DateTime PublicationDate { get; set; }

        public Paper(string title, Person author, DateTime publicationDate)
        {
            Title = title;
            Author = author;
            PublicationDate = publicationDate;
        }

        public Paper()
        {
            Title = "Без названия";
            Author = new Person();
            PublicationDate = new DateTime(2020, 1, 1);
        }

        public override string ToString()
        {
            return $"Публикация: \"{Title}\", автор: {Author}, дата публикации: {PublicationDate:dd.MM.yyyy}";
        }
    }
}
