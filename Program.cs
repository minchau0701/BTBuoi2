using BTStudent_Buổi2;

List<Student> ds = new List<Student>()
{ 
new Student(1, "An", 15),
new Student(2, "Binh", 17),
new Student(3, "Chung", 18),
new Student(4, "Dung", 20),
new Student(5, "Hoa", 16)
};

//a. In ds
Console.WriteLine(" DANH SACH HOC SINH ");
foreach (Student s in ds)
    s.Show();

//b.tim tuoi 15 den 18
Console.WriteLine("\nTUOI TU 15 DEN 18 ");
foreach (Student s in ds.Where(s => s.Age >= 15 && s.Age <= 18))
    s.Show();

//c.ten bat dau bang A
Console.WriteLine("\nTEN BAT DAU BANG A");
foreach (Student s in ds.Where(s => s.Name.StartsWith("A")))
    s.Show();

//d.tong tuoi
Console.WriteLine("\nTONG TUOI");
Console.WriteLine(ds.Sum(s => s.Age));

//e.tuoi lon nhat
Console.WriteLine("\nTUOI LON NHAT");
int max = ds.Max(s => s.Age);
foreach (Student s in ds.Where(s => s.Age == max))
    s.Show();

//f.sap xep tang dan
Console.WriteLine("\nSAP XEP TANG DAN");
foreach (Student s in ds.OrderBy(s => s.Age))
    s.Show();

Console.ReadLine();


