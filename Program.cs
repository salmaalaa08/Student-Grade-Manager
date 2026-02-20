namespace StudentGradeManager
{
    class Program
    {
        static void Main()
        {
            int[] grades = new int[5];
            for (int i = 0; i < 5; i++)
            {
                Console.Write($"Enter score for Student {i + 1}: ");
                grades[i] = int.Parse(Console.ReadLine());

            }
            Console.WriteLine();
            Console.WriteLine("--- Report ---");
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine($"Student {i + 1}: {grades[i]} -> Grade: {GetGrades(grades[i])}");
            }
            Console.WriteLine();
            Console.WriteLine($"Average: {CalculateAverage(grades)}");
            GetMinMax(grades, out int min, out int max);
            Console.WriteLine($"Highest Score: {max}");
            Console.WriteLine($"Lowest Score: {min}");
        }

        static Grade GetGrades(int grade)
        {
            if(grade >= 90)
                return Grade.A;
            else if(grade >= 80)
                return Grade.B;
            else if(grade >= 70)
                return Grade.C;
            else if(grade >= 60)
                return Grade.D;
            else return Grade.F;
        }

        static double CalculateAverage(int[] grades)
        {
            int sum = 0;
            foreach (var item in grades)
            {
                sum += item;
            }
            return (double)sum/5;
        }

        static void GetMinMax (int[] grades, out int min, out int max)
        {
            min = grades[0];
            max = grades[0];
            foreach (var item in grades)
            {
                if(item < min)
                    min = item;
                if(item > max)
                    max = item;
            }
            max = grades[0];
            
        }
    }
}