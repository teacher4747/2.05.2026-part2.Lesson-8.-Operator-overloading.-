using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace _2._05._2026__part2_
{
    public class Applicant
    {
        private string fullName;
        private double averageGrade;
        private int personalAchievements;
        private DateTime applicationDate;

        public Applicant(string fullName, double averageGrade, int personalAchievements, DateTime applicationDate)
        {
            this.fullName = fullName;
            this.averageGrade = averageGrade;
            this.personalAchievements = personalAchievements;
            this.applicationDate = applicationDate;
        }

       
        public double AverageGrade
        {
            get { return averageGrade; }
        }

      
        public string FullName
        {
            get { return fullName; }
        }

        public DateTime ApplicationDate
        {
            get { return applicationDate; }
        }

        // Перегрузка операторов < и >
        public static bool operator <(Applicant a, Applicant b)
        {
            if (a.averageGrade != b.averageGrade)
                return a.averageGrade < b.averageGrade;
            return a.personalAchievements < b.personalAchievements;
        }

        public static bool operator >(Applicant a, Applicant b)
        {
            if (a.averageGrade != b.averageGrade)
                return a.averageGrade > b.averageGrade;
            return a.personalAchievements > b.personalAchievements;
        }

        public override string ToString()
        {
            return $"{fullName}, ср.балл: {averageGrade}, личн.дост.: {personalAchievements}, дата: {applicationDate.ToShortDateString()}";
        }
    }
}