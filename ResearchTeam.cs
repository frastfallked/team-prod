using System;
using System.Text;

namespace ResearchTeamApp
{
    public class ResearchTeam
    {
        private string researchTopic;
        private string organization;
        private int registrationNumber;
        private TimeFrame duration;
        private Paper[] papers;

        public ResearchTeam(string researchTopic, string organization,
                            int registrationNumber, TimeFrame duration)
        {
            this.researchTopic = researchTopic;
            this.organization = organization;
            this.registrationNumber = registrationNumber;
            this.duration = duration;
            this.papers = new Paper[0];
        }

        public ResearchTeam()
        {
            researchTopic = "Без темы";
            organization = "Не указана";
            registrationNumber = 0;
            duration = TimeFrame.Year;
            papers = new Paper[0];
        }

        public string ResearchTopic
        {
            get { return researchTopic; }
            set { researchTopic = value; }
        }

        public string Organization
        {
            get { return organization; }
            set { organization = value; }
        }

        public int RegistrationNumber
        {
            get { return registrationNumber; }
            set { registrationNumber = value; }
        }

        public TimeFrame Duration
        {
            get { return duration; }
            set { duration = value; }
        }

        public Paper[] Papers
        {
            get { return papers; }
            set { papers = value; }
        }

        // Публикация с самой поздней датой выхода; null, если список пуст
        public Paper LatestPaper
        {
            get
            {
                if (papers == null || papers.Length == 0)
                {
                    return null;
                }

                Paper latest = papers[0];
                for (int i = 1; i < papers.Length; i++)
                {
                    if (papers[i].PublicationDate > latest.PublicationDate)
                    {
                        latest = papers[i];
                    }
                }
                return latest;
            }
        }

        // true, если продолжительность исследований совпадает с индексом
        public bool this[TimeFrame index]
        {
            get { return duration == index; }
        }

        public void AddPapers(params Paper[] newPapers)
        {
            if (newPapers == null || newPapers.Length == 0)
            {
                return;
            }

            if (papers == null)
            {
                papers = new Paper[0];
            }

            Paper[] result = new Paper[papers.Length + newPapers.Length];
            papers.CopyTo(result, 0);
            newPapers.CopyTo(result, papers.Length);
            papers = result;
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder(ToShortString());
            sb.AppendLine();
            sb.AppendLine("Список публикаций:");

            if (papers == null || papers.Length == 0)
            {
                sb.AppendLine("  (пусто)");
            }
            else
            {
                foreach (Paper paper in papers)
                {
                    sb.AppendLine("  " + paper);
                }
            }
            return sb.ToString();
        }

        public virtual string ToShortString()
        {
            return $"Тема: {researchTopic}; организация: {organization}; " +
                   $"регистрационный номер: {registrationNumber}; продолжительность: {duration}";
        }
    }
}
