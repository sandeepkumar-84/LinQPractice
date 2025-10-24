// See https://aka.ms/new-console-template for more information

using System.Collections.Immutable;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

var numbers = new List<int> { 1, 2, 3, 4, 5, 6 };

var names = new string[] { "Adam", "Alex", "John", "Bob" };

var students = new List<string> { "Zoe", "Adam", "John" };

var res = numbers.Where(x => x % 2 == 0);

var people = new[]
{
    new { Name = "Sandeep", Age = 38 },
    new { Name = "Amit", Age = 28 },
    new { Name = "Zara", Age = 22 },
    new { Name = "Bob", Age = 30 }
};

var employees = new[]
{
    new { Name = "John", Age = 25 },
    new { Name = "Jane", Age = 35 },
    new { Name = "Mike", Age = 40 }
};

var employeesDept = new[]
{
    new { Name = "John", Dept = "HR" },
    new { Name = "Jane", Dept = "IT" },
    new { Name = "Mike", Dept = "IT" }
};

var studentsJoin = new[]
{
    new { Id = 1, Name = "John" },
    new { Id = 2, Name = "Jane" },
    new { Id = 3, Name = "Hazel" }
};
var marks = new[]
{
    new { Id = 1, Score = 80 },
    new { Id = 2, Score = 90 }
};

var list1 = new[] { 1, 2, 3 };
var list2 = new[] { 2, 3, 4 };
var emps = new[]
{
    new { Name = "John", Dept = "IT", Salary = 6000 },
    new { Name = "Jane", Dept = "IT", Salary = 7000 },
    new { Name = "Mary", Dept = "HR", Salary = 5000 },
    new { Name = "Glen", Dept = "HR", Salary = 5000 },
    new { Name = "Hazel", Dept = "IT", Salary = 6000 }
};



var empsv1 = new[]
{
    new { Name = "John1", Dept = "IT", Salary = 6000 },
    new { Name = "John2", Dept = "IT", Salary = 7000 },
    new { Name = "John3", Dept = "IT", Salary = 8000 },
    new { Name = "Jane1", Dept = "IT", Salary = 9000 },
    new { Name = "Mary1", Dept = "HR", Salary = 5000 },
    new { Name = "Mary2", Dept = "HR", Salary = 4000 },
    new { Name = "Mary3", Dept = "HR", Salary = 3000 },
    new { Name = "Mary4", Dept = "Admin", Salary = 2000 },
    new { Name = "Mary5", Dept = "Admin", Salary = 1000 },
    new { Name = "Mary6", Dept = "Admin", Salary = 4000 }
};

var empsv2 = new[]
{
    new { Name = "John", Dept = "IT", Title = "Developer" },
    new { Name = "Jane", Dept = "IT", Title = "Developer" },
    new { Name = "Mike", Dept = "IT", Title = "Manager" },
    new { Name = "Mary", Dept = "HR", Title = "Manager" },
    new { Name = "Lucy", Dept = "HR", Title = "Recruiter" }
};


var products = new[]
{
    new { Category = "Electronics", Name = "Phone", Price = 500 },
    new { Category = "Electronics", Name = "Laptop", Price = 1000 },
    new { Category = "Clothing", Name = "Shirt", Price = 50 },
    new { Category = "Clothing", Name = "Jeans", Price = 70 }
};

var studentsV2 = new[]
{
    new { Id = 1, Name = "John" },
    new { Id = 2, Name = "Jane" },
    new { Id = 3, Name = "Mark" }
};

var enrollments = new[]
{
    new { StudentId = 1, Course = "Math" },
    new { StudentId = 1, Course = "Science" },
    new { StudentId = 2, Course = "Math" },
    new { StudentId = 3, Course = "Math" },
    new { StudentId = 3, Course = "Science" }
};

var marksV1 = new[]
{
    new { StudentId = 1, Subject = "Math", Marks = 85 },
    new { StudentId = 1, Subject = "Science", Marks = 90 },
    new { StudentId = 2, Subject = "Math", Marks = 95 }
};

//foreach (var item in res)
//{
//    LinqHelper.Display(item);
//}

//var res1 = names.Where(x=>x.StartsWith("A"));

//foreach (var item in res1)
//{
//    LinqHelper.Display(item);
//}


//foreach (var x in students.OrderBy(x=>x))
//{
//    LinqHelper.Display(x);
//}

//var namesonly = people.Select(x => x.Name);

//foreach (var x in namesonly)
//{
//    LinqHelper.Display(x);
//}


//LinqHelper.Display(employees.Where(e => e.Age > 30).Select(s => s.Name));

//LinqHelper.Display(employees.Select(e => e.Name.ToUpper()));

//LinqHelper.Display(employees.Average(x => x.Age));
//LinqHelper.Display(employees.Sum(x => x.Age));

//LinqHelper.Display(employees.Any(x => x.Age > 50));

//LinqHelper.Display(employees.OrderBy(x=>x.Age).Take(1));
//LinqHelper.Display(employees.OrderBy(x => x.Age).First());

//foreach (var x in employeesDept.GroupBy(d => d.Dept))
//{
//    LinqHelper.Display(x.Key + ": " + string.Join(", ", x.Select(e=>e.Name)));
//}

//var t = (from s in studentsJoin join m in marks on s.Id equals m.Id select new { s.Name, m.Score });

//var t1 = studentsJoin.Join(marks, s => s.Id, m => m.Id, (s, m) => new { s.Name, m.Score });

//var t2 = (
//            from s in studentsJoin
//            join
//            m in marks on s.Id equals m.Id
//            into gj
//            from sub in gj.DefaultIfEmpty()
//            select new { s.Name, Score = sub?.Score ?? 0 }
//          );

//var t3 = studentsJoin.GroupJoin(
//                marks, 
//                s => s.Id, 
//                m => m.Id, 
//                (s, gj) => new { s, gj }
//                ).SelectMany(
//                                x => x.gj.DefaultIfEmpty(), 
//                                (x, sub) => new { x.s.Name, Score = sub?.Score ?? 0 }
//                        );

//LinqHelper.Display(t2);

//LinqHelper.Display(list1.ElementAt(1));
//LinqHelper.Display(list1.ElementAtOrDefault(10));
//LinqHelper.Display(marks.ElementAtOrDefault(10));

//var dict1 = employees.ToDictionary(e => e.Name, e => e.Age);

//foreach (var kvp in dict1)
//{
//    Console.WriteLine($"Key: {kvp.Key}, Value: {kvp.Value}");
//}

//var dp = emps.GroupBy(e => e.Dept);

//foreach (var x in dp)
//{ 
//    LinqHelper.Display($"Department: {x.Key}, Total Salary: {x.Sum(e => e.Salary)}");
//}

//var dp1 = emps.GroupBy(g => g.Dept).Select(g => new { Dept = g.Key, Total = g.Sum(x => x.Salary) });

//LinqHelper.Display(dp1);


//var empGr = empsv1.GroupBy(e => e.Dept);
//var empGrV1 = empsv1.GroupBy(e => e.Dept).Select(x=>x.OrderByDescending(y=>y.Salary).Take(2));

////foreach (var group in empGr)
////{
////    Console.WriteLine($"Department: {group.Key}");
////    foreach (var emp in group.OrderByDescending(x=>x.Salary).Take(2))
////    {
////        Console.WriteLine($"\tEmployee: {emp.Name}, Salary: {emp.Salary}");
////    }
////}

//foreach (var group in empGrV1)
//{
//    LinqHelper.Display(group);
//}


//var emplist = new[] { new Employee("John", 25), new Employee("Mary", 21), new Employee("Jane", 31) };

//var empWithAEUsingExtMethod =  emplist.EmployeeNameExtMethod("a").EmployeeNameExtMethod("e");


//var empWithAEUsingExtFilter = emplist.EmployeeNameFilter(x=>x.Name.Contains("a")).EmployeeNameFilter(x => x.Name.Contains("e"));


//var simplefilter = emplist.Where(x=>x.Name.Contains("a")).Where(x => x.Name.Contains("e"));

//foreach (var emp in empWithAEUsingExtMethod)
//{
//    LinqHelper.Display(emp.Name);
//}

//foreach (var emp in empWithAEUsingExtFilter)
//{
//    LinqHelper.Display(emp.Name);
//}

//foreach (var emp in simplefilter)
//{
//    LinqHelper.Display(emp.Name);
//}


//var commonSalary = (
//                        from emp1 in emps
//                        join
//                        emp2 in emps on emp1.Salary equals emp2.Salary
//                        where emp1.Name != emp2.Name
//                        select new { emp1.Name, emp1.Salary }
//                    );

//LinqHelper.Display(commonSalary);


//var duplicates2 = emps
//    .GroupBy(e => e.Salary)
//    .Where(g => g.Count() > 1);

//foreach (var group in duplicates2)
//{
//    Console.WriteLine($"Salary: {group.Key}");
//    foreach (var emp in group)
//    {
//        Console.WriteLine($"\tEmployee: {emp.Name}");
//    }
//}

//Console.WriteLine("xxxxxxxxxxxxxxxxxxxx");

//var duplicates1 = emps
//    .GroupBy(e => e.Salary)
//    .Where(g => g.Count() > 1)
//    .SelectMany(g => g);

//foreach (var e in duplicates1)
//    Console.WriteLine($"{e.Name} - {e.Salary}");


//var res1 = products.GroupBy(p => p.Category);

//foreach (var product in res1)
//{ 
//    Console.WriteLine($"Category: {product.Key}");

//   var avg =  product.Average(x => x.Price);
//    Console.WriteLine($"Average Price: {avg}");
//}

//var avgPr = products.GroupBy(p => p.Category).Select(g => new { g.Key, Avg = g.Average(x => x.Price) });

//foreach (var item in avgPr)
//{
//    Console.WriteLine($"Category: {item.Key}, Average Price: {item.Avg}");
//}




var stdMoreThan1 = enrollments.GroupBy(e => e.StudentId).Where(g => g.Count() > 1).Select(g => new { g.Key });

var t = studentsV2.Join(stdMoreThan1, e => e.Id, i => i.Key, (e, i) => new { e.Id, e.Name });

//foreach (var item in t)
//{
//    LinqHelper.Display($"Id: {item.Id}, Name: {item.Name}");
//}

// creates group automatically- into grp
var stdMoreThan1V2 = (
                        from std in studentsV2
                        join
                        enr in enrollments on std.Id equals enr.StudentId into grp
                        where grp.Count() > 1
                        select new { std.Id, std.Name, Courses = grp.Select(c=>c.Course)}
                     );

//foreach (var item in stdMoreThan1V2)
//{
//    Console.WriteLine($"Id: {item.Id}, Name: {item.Name}, Courses: {string.Join(", ", item.Courses)}");
//}



var stdv3 = studentsV2.Join(enrollments, outer => outer.Id, inner => inner.StudentId, (outer, inner) => new { outer.Id, outer.Name, inner.Course }).GroupBy(x=>x.Id).Where(x=>x.Count() > 1).DistinctBy(x => x.Key);


var std4 = studentsV2.GroupJoin(
    enrollments, 
    outer => outer.Id, 
    inner => inner.StudentId, 
    (o, grp) => new { o.Id, o.Name, Course = grp.Select(x => x.Course) }
    ).Where(x=>x.Course.Count()>1);

//foreach (var item in stdv3)
//{
//    LinqHelper.Display($"{item.Key}");
//}


//foreach (var item in std4)
//{
//    Console.WriteLine($"Id: {item.Id}, Name: {item.Name}, Courses: {string.Join(", ", item.Course)}");
//}


//var st5 = (
//            from s in studentsV2
//            join
//            m in marksV1 on s.Id equals m.StudentId into gj
//            select new { s.Id, s.Name, TotalMarks = gj.Sum(x=>x.Marks)}
//          );

//var std6 = studentsV2.GroupJoin(marksV1, o => o.Id, i => i.StudentId, (o, grp) => new { o.Id, o.Name, TotalMarks = grp.Sum(x => x.Marks) });

//foreach (var item in st5)
//{
//    Console.WriteLine($"Id: {item.Id}, Name: {item.Name}, Total Marks: {item.TotalMarks}");
//}

//foreach (var item in std6)
//{
//    Console.WriteLine($"Id: {item.Id}, Name: {item.Name}, Total Marks: {item.TotalMarks}");
//}


//var pplCat = people.Select(p => new { p.Name, p.Age, category = p.Age > 20 ? "Adult" : "Kid" });

//foreach (var person in pplCat)
//{
//    LinqHelper.Display($"Name: {person.Name}, Age: {person.Age}, Category: {person.category}");
//}


//var nam = (from name in names where name.ToLower().Contains('a') && name.ToLower().Contains('e')  select name);
//foreach (var item in nam)
//{
//   Console.WriteLine(item);
//}

var nam1 = (
                from name in names
                let lname = name.ToLower()
                where lname.Contains('a') && lname.Contains('e')
                select new { orig = name, Lower = lname }
           );

//foreach (var item in nam1)
//    Console.WriteLine($"Original: {item.orig}, Lowercase: {item.Lower}");


var grpByemp = empsv2.GroupBy(e => e.Dept).Select(g => new { Dept = g.Key, Title = g.Select(t => t.Title), Names = g.Select(x => x.Name)});

var grpByempV2 = empsv2.GroupBy(e => e.Dept).
                        Select
                        (
                            g => new 
                            { 
                               Dept = g.Key, 
                               Titles = g.
                                GroupBy(t => t.Title).
                                Select
                                        (
                                            n => new
                                                {
                                                    Title = n.Key,
                                                    Names = n.
                                                Select(n => n.Name)
                                                }
                                        ) 
                            }
                        );

//foreach (var item in grpByemp)
//{
//    Console.WriteLine($"Department: {item.Dept}, Titles: {string.Join(", ", item.Title)}, Names: {string.Join(", ", item.Names)}");
//}

foreach ( var item in grpByempV2)
{
    Console.WriteLine($"Key = {item.Dept}");
    foreach (var titleGroup in item.Titles)
    {
        Console.WriteLine($"\tTitle: {titleGroup.Title}, Names: {string.Join(", ", titleGroup.Names)}");
    }
}

Console.ReadLine();

public static class LinqHelper
{
    public static void Display<T>(T displayItem)
    { 
        Console.WriteLine($"Displaying from LinqHelper1 {displayItem}");
    }

    public static void Display<T>(IEnumerable<T> displayItems)
    {
        foreach (var item in displayItems)
        {
            Console.WriteLine($"Displaying from LinqHelper2 {item}");
        }
    }

    public static IEnumerable<Employee> EmployeeNameExtMethod(this IEnumerable<Employee> query, string match) 
    {
        return query.Where(x=>x.Name.Contains(match));
    }

    public static IEnumerable<Employee> EmployeeNameFilter(this IEnumerable<Employee> source, Func<Employee, bool> predicate)
    {
        var res = new List<Employee>();

        foreach (var item in source)
        {
            if (predicate(item))
            { 
                res.Add(item);
            }
        }

        return res;

    }
}

public class Employee
{
    public string Name { get; set; }
    public int Age { get; set; }

    public Employee(string n, int a)
    {
        Name = n;
        Age = a;
    }
}



