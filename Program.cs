using StudentApp;

using (var db = new SchoolContext())
{
    // Ensure the database and table are created based on our Student class (Code-First)
    db.Database.EnsureCreated();

    // Create and save a new student
    var student = new Student { Name = "Allen Omoruyi" };
    db.Students.Add(student);
    db.SaveChanges();

    Console.WriteLine("A new student was inserted with StudentId: {0}", student.StudentId);
}
