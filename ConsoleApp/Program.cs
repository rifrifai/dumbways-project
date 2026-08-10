class Program
{
    // public class Student
    // {
    //     public string Name { get; set; } 
    //     public int Score { get; set; } 
    //     public string Grade { get; set; }
    // }

    static void Main()
    {
        decimal price = 423.000;
        if (price >= 200.000)
        {
            price;
        }





        // Data awal 
        // List<Student> students = new List<Student> 
        // { 
        //     new Student { Name = "Andi", Score = 85 }, 
        //     new Student { Name = "Budi", Score = 72 }, 
        //     new Student { Name = "Cici", Score = 90 }, 
        //     new Student { Name = "Doni", Score = 60 }, 
        //     new Student { Name = "Eka", Score = 75 } 
        // };

        // Case 1: urutkan skor tertinggi ke terendah 
        // var sortedStudents = students.OrderByDescending(s => s.Score).ToList(); 
        // Console.WriteLine("=== Case 1: Leaderboard ==="); 
        // int rank = 1; 
        // foreach (var s in sortedStudents) 
        // { 
        //     Console.WriteLine($"{rank}. {s.Name} - {s.Score}"); rank++; 
        // }

        // Case 2: hitung nilai rata-rata 
        // double average = students.Average(s => s.Score); 
        // Console.WriteLine("\n=== Case 2: Nilai Rata-rata ==="); 
        // Console.WriteLine($"Nilai rata-rata: {average:F1}");

        // Case 3: tampilkan siswa di atas rata-rata 
        // var aboveAverage = students.Where(s => s.Score > average).ToList(); 
        // Console.WriteLine("\n=== Case 3: Siswa di atas rata-rata ==="); 
        // foreach (var s in aboveAverage) 
        // { 
        //     Console.WriteLine($"{s.Name} - {s.Score}"); 
        // }

        // Case 4 (tambahan): Tambahkan grade huruf 
        // foreach (var s in students) 
        // { 
        //     if (s.Score >= 85) s.Grade = "A"; 
        //     else if (s.Score >= 70) s.Grade = "B"; 
        //     else if (s.Score >= 60) s.Grade = "C"; 
        //     else s.Grade = "D"; 
        // } 
        
        // Console.WriteLine("\n=== Case 4: Grade Huruf ==="); 
        // foreach (var s in sortedStudents) { 
        //     Console.WriteLine($"{s.Name} - {s.Score} ({s.Grade})"); 
        // } 
        // Console.WriteLine("\nProgram selesai. Tekan Enter untuk keluar!"); 
        // Console.ReadLine();
    }
}