using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace _2._05._2026__part2_
{
    public static class Admission
    {
        private static double passingScore = 4.5;

        public static bool CheckPassing(Applicant applicant)
        {
            
            return applicant.AverageGrade >= passingScore;
        }

        public static double PassingScore
        {
            get { return passingScore; }
            set { passingScore = value; }
        }
    }
}
