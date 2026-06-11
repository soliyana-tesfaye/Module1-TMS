/*
using System;
using System.Collections.Generic;
using System.Linq;
using TMSCore.Models;
List<Student> students = new List<Student>
        {
            new Student { Id = 1, Name = "Alice", Age = 20, Gpa = 3.5 },
            new Student { Id = 2, Name = "Bob", Age = 22, Gpa = 2.8 },
            new Student { Id = 3, Name = "Charlie", Age = 21, Gpa = 3.9 }
        };
         var highGpaStudents = students.Where(s => s.Gpa >= 3.0).ToList();
        Console.WriteLine("Students with GPA >= 3.0:");
        foreach (var student in highGpaStudents)
        {
            Console.WriteLine($"{student.Name} - GPA: {student.Gpa}");
        }
         var nameFilter = students.Where(s => s.Name.Contains("a")).ToList();
        Console.WriteLine("\nStudents with 'a' in their name:");
        foreach (var student in nameFilter)
        {
            Console.WriteLine(student.Name);
        }
        var ageFilter = students.Where(s => s.Age > 20).ToList();
        Console.WriteLine("\nStudents older than 20:");
        foreach (var student in ageFilter)
        {
            Console.WriteLine($"{student.Name} - Age: {student.Age}");
        }
*/
/*

using System.Diagnostics;
var sw = Stopwatch.StartNew();
for(int i=0;i<5;i++)
{
    Thread.Sleep(300);
}
Console.WriteLine($" Async sequential: {sw.ElapsedMilliseconds}ms");
sw.Restart();
var tasks=Enumerable.Range(0,5).Select(_ => Task.Delay(300));
await Task.WhenAll(tasks);
Console.WriteLine($"Async Parallel: {sw.ElapsedMilliseconds}ms");
*/

using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using TMSCore.Models;

var sw=Stopwatch.StartNew();
async Task<Student> FetchStudentAsync(string id)
{
Console.WriteLine($" Fetching {id}...");
await Task.Delay(300); // Simulate database latency
return new Student
{
Id = id,
Name=$"Student-{id}",
Age = 20,
GPA=id switch
{
"S1" => 3.8m,
"S2" => 2.4m,
"S3" => 3.5m,
"S4" => 1.9m,
"S5" => 3.2m,
_ =>2.5m
}

};

}

async Task<Course> FetchCourseAsync(string code)
{
Console.WriteLine($" Fetching course {code}...");
await Task.Delay(200); // Simulate database latency
return new Course
{
Code = code,
Title = $"Course-{code}",
Capacity = code switch
{
"CRS-101" => 2,
"CRS-201" => 30,
"CRS-301" => 15,
_ =>25
}
};
}
sw.Restart();
// Start all fetches simultaneously students AND courses
string[] studentIds = ["S1", "S2", "S3", "S4", "S5"];
string[] courseCodes = ["CRS-101", "CRS-201", "CRS-301"];
var studentTasks = studentIds.Select(id => FetchStudentAsync(id));
var courseTasks = courseCodes.Select(code => FetchCourseAsync(code));
// Both arrays load concurrently
Student[] students = await Task.WhenAll(studentTasks);
Course[] courses = await Task.WhenAll(courseTasks);
Console.WriteLine($"\nLoaded {students.Length} students and {courses.Length} courses in {sw.ElapsedMilliseconds}ms");
foreach (var s in students)
{
Console.WriteLine($" {s.Name} GPA: {s.GPA}");
}

 