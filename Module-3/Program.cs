using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.Json;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Net;
using Microsoft.Data.SqlClient;


// ============================================================
// C# AND ADO.NET EXERCISES
// ============================================================

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.Clear();

            Console.WriteLine("================================");
            Console.WriteLine("      C# UPSKILLING MODULE");
            Console.WriteLine("================================");
            Console.WriteLine();

            Console.WriteLine("1.  Hello World");
            Console.WriteLine("2.  Value and Reference Types");
            Console.WriteLine("3.  Primary Constructor");
            Console.WriteLine("4.  var and new()");
            Console.WriteLine("5.  Conditional Logic and Grade");
            Console.WriteLine("6.  Loops");
            Console.WriteLine("7.  Method Overloading");
            Console.WriteLine("8.  ref, out and in");
            Console.WriteLine("9.  Local Function");
            Console.WriteLine("10. Constructors");
            Console.WriteLine("11. Access Modifiers");
            Console.WriteLine("12. Properties and Backing Field");
            Console.WriteLine("13. Records and init");
            Console.WriteLine("14. Inheritance");
            Console.WriteLine("15. Abstract Class and Interface");
            Console.WriteLine("16. Null References");
            Console.WriteLine("17. Null Conditional");
            Console.WriteLine("18. Required Modifier");
            Console.WriteLine("19. List and Dictionary");
            Console.WriteLine("20. LINQ");
            Console.WriteLine("21. Pattern Matching");
            Console.WriteLine("22. Tuples");
            Console.WriteLine("23. Async Programming");
            Console.WriteLine("24. JSON");
            Console.WriteLine("25. Streams");
            Console.WriteLine("26. Race Condition");
            Console.WriteLine("27. Deadlock");
            Console.WriteLine("28. Trace Logging");
            Console.WriteLine("29. XSS Input Sanitization");
            Console.WriteLine("30. ADO.NET CRUD");
            Console.WriteLine("0.  Exit");

            Console.WriteLine();
            Console.Write("Enter exercise number: ");

            string? input = Console.ReadLine();

            Console.Clear();

            switch (input)
            {
                case "1":
                    HelloWorld();
                    break;

                case "2":
                    ValueReferenceExample();
                    break;

                case "3":
                    PrimaryConstructorExample();
                    break;

                case "4":
                    TypeInferenceExample();
                    break;

                case "5":
                    GradeExample();
                    break;

                case "6":
                    LoopExample();
                    break;

                case "7":
                    MethodOverloadingExample();
                    break;

                case "8":
                    RefOutInExample();
                    break;

                case "9":
                    LocalFunctionExample();
                    break;

                case "10":
                    ConstructorExample();
                    break;

                case "11":
                    AccessModifierExample();
                    break;

                case "12":
                    ProductExample();
                    break;

                case "13":
                    RecordExample();
                    break;

                case "14":
                    InheritanceExample();
                    break;

                case "15":
                    AbstractInterfaceExample();
                    break;

                case "16":
                    NullReferenceExample();
                    break;

                case "17":
                    ContactExample();
                    break;

                case "18":
                    RequiredExample();
                    break;

                case "19":
                    ListDictionaryExample();
                    break;

                case "20":
                    LinqExample();
                    break;

                case "21":
                    PatternMatchingExample();
                    break;

                case "22":
                    TupleExample();
                    break;

                case "23":
                    Exercise23().Wait();
                    break;

                case "24":
                    JsonExample();
                    break;

                case "25":
                    StreamExample();
                    break;

                case "26":
                    RaceConditionExample();
                    break;

                case "27":
                    DeadlockExample();
                    break;

                case "28":
                    TraceExample();
                    break;

                case "29":
                    XssExample();
                    break;

                case "30":
                    AdoNetExample();
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }

            Console.WriteLine();
            Console.WriteLine("Press Enter to return to the menu...");
            Console.ReadLine();
        }
    }


    // ============================================================
    // 1. HELLO WORLD
    // ============================================================

    static void HelloWorld()
    {
        Console.WriteLine("Exercise 1");

        Console.WriteLine("Hello World");

        Console.WriteLine();
    }


    // ============================================================
    // 2. VALUE TYPES AND REFERENCE TYPES
    // ============================================================

    static void ValueReferenceExample()
    {
        Console.WriteLine("Exercise 2");

        int number = 10;

        Person person = new Person(
            "Alice",
            20
        );

        Console.WriteLine("Before method:");
        Console.WriteLine(number);
        Console.WriteLine(person.Name);

        ChangeValue(number);
        ChangePerson(person);

        Console.WriteLine("After method:");
        Console.WriteLine(number);
        Console.WriteLine(person.Name);

        Console.WriteLine();
    }


    static void ChangeValue(int number)
    {
        number = 50;
    }


    static void ChangePerson(Person person)
    {
        person.Name = "Bob";
    }


    // ============================================================
    // 3. PRIMARY CONSTRUCTOR
    // ============================================================

    static void PrimaryConstructorExample()
    {
        Console.WriteLine("Exercise 3");

        Person person =
            new Person("Devi", 20);

        person.Display();

        Console.WriteLine();
    }


    // ============================================================
    // 4. VAR AND NEW()
    // ============================================================

    static void TypeInferenceExample()
    {
        Console.WriteLine("Exercise 4");

        var number = 10;
        var name = "Alice";
        var person = new Person("Bob", 22);

        Console.WriteLine(
            $"{number} - {number.GetType()}"
        );

        Console.WriteLine(
            $"{name} - {name.GetType()}"
        );

        Console.WriteLine(
            $"{person.Name} - {person.GetType()}"
        );

        Console.WriteLine();
    }


    // ============================================================
    // 5. CONDITIONAL LOGIC AND GRADE
    // ============================================================

    static void GradeExample()
    {
        Console.WriteLine("Exercise 5");

        Console.Write("Enter score: ");

        int score = Convert.ToInt32(
            Console.ReadLine()
        );

        if (score >= 90)
        {
            Console.WriteLine("Grade: A");
        }
        else if (score >= 80)
        {
            Console.WriteLine("Grade: B");
        }
        else if (score >= 70)
        {
            Console.WriteLine("Grade: C");
        }
        else if (score >= 60)
        {
            Console.WriteLine("Grade: D");
        }
        else
        {
            Console.WriteLine("Grade: F");
        }


        string grade = score switch
        {
            >= 90 => "A",
            >= 80 => "B",
            >= 70 => "C",
            >= 60 => "D",
            _ => "F"
        };

        Console.WriteLine(
            "Switch result: " + grade
        );

        Console.WriteLine();
    }


    // ============================================================
    // 6. LOOPS
    // ============================================================

    static void LoopExample()
    {
        Console.WriteLine("Exercise 6");

        int[] numbers =
        {
            1, 2, 3, 4, 5
        };


        Console.WriteLine("for loop:");

        for (int i = 0; i < numbers.Length; i++)
        {
            if (numbers[i] == 3)
                continue;

            Console.WriteLine(numbers[i]);
        }


        Console.WriteLine("foreach loop:");

        foreach (int number in numbers)
        {
            Console.WriteLine(number);
        }


        Console.WriteLine("while loop:");

        int j = 0;

        while (j < numbers.Length)
        {
            if (numbers[j] == 5)
                break;

            Console.WriteLine(numbers[j]);

            j++;
        }


        Console.WriteLine("do-while loop:");

        int k = 0;

        do
        {
            Console.WriteLine(numbers[k]);

            k++;

        } while (k < numbers.Length);


        Console.WriteLine();
    }


    // ============================================================
    // 7. METHOD OVERLOADING
    // ============================================================

    static void MethodOverloadingExample()
    {
        Console.WriteLine("Exercise 7");

        Console.WriteLine(
            CalculateTotal(10, 20)
        );

        Console.WriteLine(
            CalculateTotal(10.5, 20.5, 30.5)
        );

        Console.WriteLine();
    }


    static int CalculateTotal(int a, int b)
    {
        return a + b;
    }


    static double CalculateTotal(
        double a,
        double b,
        double c)
    {
        return a + b + c;
    }


    // ============================================================
    // 8. REF, OUT AND IN
    // ============================================================

    static void RefOutInExample()
    {
        Console.WriteLine("Exercise 8");

        int number = 10;

        Console.WriteLine(
            "Before ref: " + number
        );

        ChangeUsingRef(ref number);

        Console.WriteLine(
            "After ref: " + number
        );


        int result;

        ChangeUsingOut(out result);

        Console.WriteLine(
            "Out value: " + result
        );


        int value = 20;

        ShowUsingIn(in value);

        Console.WriteLine();
    }


    static void ChangeUsingRef(ref int number)
    {
        number = number + 10;
    }


    static void ChangeUsingOut(out int number)
    {
        number = 100;
    }


    static void ShowUsingIn(in int number)
    {
        Console.WriteLine(
            "In value: " + number
        );
    }


    // ============================================================
    // 9. LOCAL FUNCTION
    // ============================================================

    static void LocalFunctionExample()
    {
        Console.WriteLine("Exercise 9");

        int result =
            CalculateFactorial(5);

        Console.WriteLine(
            "Factorial: " + result
        );

        Console.WriteLine();
    }


    static int CalculateFactorial(int number)
    {
        int Factorial(int n)
        {
            if (n <= 1)
                return 1;

            return n * Factorial(n - 1);
        }

        return Factorial(number);
    }


    // ============================================================
    // 10. CONSTRUCTORS
    // ============================================================

    static void ConstructorExample()
    {
        Console.WriteLine("Exercise 10");

        Car car1 = new Car();

        Car car2 =
            new Car(
                "Toyota",
                "Camry",
                2024
            );

        Console.WriteLine(
            $"{car1.Make} {car1.Model} {car1.Year}"
        );

        Console.WriteLine(
            $"{car2.Make} {car2.Model} {car2.Year}"
        );

        Console.WriteLine();
    }


    // ============================================================
    // 11. ACCESS MODIFIERS
    // ============================================================

    static void AccessModifierExample()
    {
        Console.WriteLine("Exercise 11");

        AccessExample example =
            new AccessExample();

        Console.WriteLine(
            example.PublicValue
        );

        example.ShowPrivateValue();

        DerivedAccessExample derived =
            new DerivedAccessExample();

        derived.ShowProtectedValue();

        Console.WriteLine();
    }


    // ============================================================
    // 12. AUTO PROPERTIES AND BACKING FIELD
    // ============================================================

    static void ProductExample()
    {
        Console.WriteLine("Exercise 12");

        Product product =
            new Product();

        product.Name = "Laptop";

        product.Price = 50000;

        Console.WriteLine(
            product.Name
        );

        Console.WriteLine(
            product.Price
        );


        product.Price = -100;

        Console.WriteLine(
            product.Price
        );

        Console.WriteLine();
    }


    // ============================================================
    // 13. RECORDS AND INIT
    // ============================================================

    static void RecordExample()
    {
        Console.WriteLine("Exercise 13");

        Employee employee =
            new Employee
            {
                Name = "Alice",
                Age = 25
            };


        Employee modifiedEmployee =
            employee with
            {
                Age = 26
            };


        Console.WriteLine(
            $"Original: {employee.Name}, {employee.Age}"
        );

        Console.WriteLine(
            $"Modified: {modifiedEmployee.Name}, {modifiedEmployee.Age}"
        );

        Console.WriteLine();
    }


    // ============================================================
    // 14. INHERITANCE AND OVERRIDING
    // ============================================================

    static void InheritanceExample()
    {
        Console.WriteLine("Exercise 14");

        Shape circle =
            new Circle();

        Shape rectangle =
            new Rectangle();

        circle.Draw();

        rectangle.Draw();

        Console.WriteLine();
    }


    // ============================================================
    // 15. ABSTRACT CLASS AND INTERFACE
    // ============================================================

    static void AbstractInterfaceExample()
    {
        Console.WriteLine("Exercise 15");

        Car2 car =
            new Car2();

        Vehicle vehicle =
            car;

        IDrivable drivable =
            car;

        vehicle.Drive();

        drivable.Start();

        Console.WriteLine();
    }


    // ============================================================
    // 16. NULL REFERENCES
    // ============================================================

    static void NullReferenceExample()
    {
        Console.WriteLine("Exercise 16");

        Person? person = null;

        string name =
            person?.Name ?? "No person found";

        Console.WriteLine(name);


        Person person2 =
            new Person("Alice", 20);

        Console.WriteLine(
            person2?.Name ?? "No name"
        );

        Console.WriteLine();
    }


    // ============================================================
    // 17. NULL CONDITIONAL CHAINING
    // ============================================================

    static void ContactExample()
    {
        Console.WriteLine("Exercise 17");

        Contact? contact = null;

        string? name =
            contact?.Name;

        Console.WriteLine(
            name ?? "Contact not found"
        );


        Contact contact2 =
            new Contact
            {
                Name = "John",
                PhoneNumber = "1234567890"
            };


        Console.WriteLine(
            contact2?.Name ?? "No name"
        );

        Console.WriteLine();
    }


    // ============================================================
    // 18. REQUIRED MODIFIER
    // ============================================================

    static void RequiredExample()
    {
        Console.WriteLine("Exercise 18");

        Student student =
            new Student
            {
                Name = "Alice",
                Age = 20
            };

        Console.WriteLine(
            $"{student.Name}, {student.Age}"
        );

        Console.WriteLine();
    }


    // ============================================================
    // 19. LIST AND DICTIONARY
    // ============================================================

    static void ListDictionaryExample()
    {
        Console.WriteLine("Exercise 19");

        List<string> names =
            new List<string>
            {
                "Alice",
                "Bob",
                "Charlie"
            };


        names.Add("Diana");

        names.Remove("Bob");


        foreach (string name in names)
        {
            Console.WriteLine(name);
        }


        Dictionary<int, string> students =
            new Dictionary<int, string>
            {
                { 1, "Alice" },
                { 2, "Bob" },
                { 3, "Charlie" }
            };


        students.Add(4, "Diana");

        students.Remove(2);


        foreach (var student in students)
        {
            Console.WriteLine(
                student.Key + " " + student.Value
            );
        }

        Console.WriteLine();
    }


    // ============================================================
    // 20. LINQ
    // ============================================================

    static void LinqExample()
    {
        Console.WriteLine("Exercise 20");

        List<Order> orders =
            new List<Order>
            {
                new Order
                {
                    OrderId = 1,
                    CustomerName = "Alice",
                    TotalAmount = 500
                },

                new Order
                {
                    OrderId = 2,
                    CustomerName = "Bob",
                    TotalAmount = 1500
                },

                new Order
                {
                    OrderId = 3,
                    CustomerName = "Charlie",
                    TotalAmount = 2500
                }
            };


        var result =
            orders
            .Where(o => o.TotalAmount > 1000)
            .Select(o => new
            {
                o.OrderId,
                o.CustomerName
            });


        foreach (var order in result)
        {
            Console.WriteLine(
                $"{order.OrderId} {order.CustomerName}"
            );
        }

        Console.WriteLine();
    }


    // ============================================================
    // 21. PATTERN MATCHING
    // ============================================================

    static void PatternMatchingExample()
    {
        Console.WriteLine("Exercise 21");

        object value = 100;

        if (value is int number)
        {
            Console.WriteLine(
                "Integer: " + number
            );
        }


        Console.WriteLine(
            GetObjectInformation(value)
        );


        value = "Hello";

        Console.WriteLine(
            GetObjectInformation(value)
        );

        Console.WriteLine();
    }


    static string GetObjectInformation(object value)
    {
        return value switch
        {
            int number =>
                "Integer: " + number,

            string text =>
                "String: " + text,

            double number =>
                "Double: " + number,

            _ =>
                "Unknown type"
        };
    }


    // ============================================================
    // 22. TUPLES
    // ============================================================

    static void TupleExample()
    {
        Console.WriteLine("Exercise 22");

        var result =
            GetStudentDetails();

        var (id, name) =
            result;

        Console.WriteLine(
            "ID: " + id
        );

        Console.WriteLine(
            "Name: " + name
        );

        Console.WriteLine();
    }


    static (int, string) GetStudentDetails()
    {
        return (1, "Alice");
    }


    // ============================================================
    // 23. ASYNC FILE UPLOAD
    // ============================================================

    static async Task Exercise23Upload()
    {
        await Task.Delay(3000);

        Console.WriteLine(
            "File uploaded successfully."
        );
    }


    static async Task Exercise23()
    {
        Console.WriteLine("Exercise 23");

        try
        {
            await Exercise23Upload();
        }
        catch (Exception ex)
        {
            Console.WriteLine(
                "Upload failed: " + ex.Message
            );
        }

        Console.WriteLine();
    }


    // ============================================================
    // 24. JSON SERIALIZATION
    // ============================================================

    static void JsonExample()
    {
        Console.WriteLine("Exercise 24");

        User user =
            new User
            {
                Name = "Alice",
                Age = 25,
                Email = "alice@example.com"
            };


        string json =
            JsonSerializer.Serialize(user);


        File.WriteAllText(
            "user.json",
            json
        );


        Console.WriteLine(
            "JSON saved:"
        );

        Console.WriteLine(json);


        string savedJson =
            File.ReadAllText(
                "user.json"
            );


        User? newUser =
            JsonSerializer.Deserialize<User>(
                savedJson
            );


        if (newUser != null)
        {
            Console.WriteLine(
                newUser.Name
            );

            Console.WriteLine(
                newUser.Age
            );

            Console.WriteLine(
                newUser.Email
            );
        }

        Console.WriteLine();
    }


    // ============================================================
    // 25. FILESTREAM AND MEMORYSTREAM
    // ============================================================

    static void StreamExample()
    {
        Console.WriteLine("Exercise 25");


        File.WriteAllText(
            "sample.txt",
            "This is sample file data."
        );


        using (
            FileStream fileStream =
            new FileStream(
                "sample.txt",
                FileMode.Open,
                FileAccess.Read
            )
        )
        {
            byte[] data =
                new byte[fileStream.Length];

            fileStream.Read(
                data,
                0,
                data.Length
            );

            string text =
                System.Text.Encoding.UTF8
                .GetString(data);

            Console.WriteLine(text);
        }


        using (
            MemoryStream memoryStream =
            new MemoryStream()
        )
        {
            byte[] data =
                System.Text.Encoding.UTF8
                .GetBytes("Hello MemoryStream");

            memoryStream.Write(
                data,
                0,
                data.Length
            );

            Console.WriteLine(
                "Bytes written: "
                + memoryStream.Length
            );
        }

        Console.WriteLine();
    }


    // ============================================================
    // 26. RACE CONDITION AND LOCK
    // ============================================================

    static void RaceConditionExample()
    {
        Console.WriteLine("Exercise 26");

        int counter = 0;

        object lockObject =
            new object();


        Thread thread1 =
            new Thread(() =>
            {
                for (int i = 0; i < 1000; i++)
                {
                    lock (lockObject)
                    {
                        counter++;
                    }
                }
            });


        Thread thread2 =
            new Thread(() =>
            {
                for (int i = 0; i < 1000; i++)
                {
                    lock (lockObject)
                    {
                        counter++;
                    }
                }
            });


        thread1.Start();

        thread2.Start();

        thread1.Join();

        thread2.Join();


        Console.WriteLine(
            "Counter: " + counter
        );

        Console.WriteLine();
    }


    // ============================================================
    // 27. DEADLOCK AND MONITOR.TRYENTER
    // ============================================================

    static void DeadlockExample()
    {
        Console.WriteLine("Exercise 27");

        object lock1 = new object();

        object lock2 = new object();


        Thread thread1 =
            new Thread(() =>
            {
                lock (lock1)
                {
                    Thread.Sleep(100);

                    if (Monitor.TryEnter(
                        lock2,
                        1000))
                    {
                        try
                        {
                            Console.WriteLine(
                                "Thread 1 got both locks."
                            );
                        }
                        finally
                        {
                            Monitor.Exit(lock2);
                        }
                    }
                    else
                    {
                        Console.WriteLine(
                            "Thread 1 could not get lock2."
                        );
                    }
                }
            });


        Thread thread2 =
            new Thread(() =>
            {
                lock (lock2)
                {
                    Thread.Sleep(100);

                    if (Monitor.TryEnter(
                        lock1,
                        1000))
                    {
                        try
                        {
                            Console.WriteLine(
                                "Thread 2 got both locks."
                            );
                        }
                        finally
                        {
                            Monitor.Exit(lock1);
                        }
                    }
                    else
                    {
                        Console.WriteLine(
                            "Thread 2 could not get lock1."
                        );
                    }
                }
            });


        thread1.Start();

        thread2.Start();

        thread1.Join();

        thread2.Join();

        Console.WriteLine();
    }


    // ============================================================
    // 28. TRACE LOGGING
    // ============================================================

    static void TraceExample()
    {
        Console.WriteLine("Exercise 28");


        TextWriterTraceListener listener =
            new TextWriterTraceListener(
                "trace.log"
            );


        Trace.Listeners.Add(listener);


        Trace.WriteLine(
            "Application started."
        );

        Trace.WriteLine(
            "This is a trace message."
        );


        Trace.Flush();


        listener.Close();


        Console.WriteLine(
            "Log written to trace.log"
        );

        Console.WriteLine();
    }


    // ============================================================
    // 29. SANITIZE INPUT / XSS
    // ============================================================

    static void XssExample()
    {
        Console.WriteLine("Exercise 29");

        Console.Write(
            "Enter some text: "
        );

        string input =
            Console.ReadLine() ?? "";


        string safeInput =
            WebUtility.HtmlEncode(
                input
            );


        Console.WriteLine(
            "Sanitized input:"
        );

        Console.WriteLine(
            safeInput
        );

        Console.WriteLine();
    }


    // ============================================================
    // 30. ADO.NET CRUD
    // ============================================================

    static void AdoNetExample()
    {
        Console.WriteLine("Exercise 30");

        Console.WriteLine(
            "ADO.NET CRUD example"
        );


        /*
         * Change this connection string according
         * to your SQL Server.
         */

        string connectionString =
            @"Server=localhost;
              Database=EmployeeDB;
              Trusted_Connection=True;
              TrustServerCertificate=True;";


        try
        {
            using (
                Microsoft.Data.SqlClient.SqlConnection connection =
                new Microsoft.Data.SqlClient.SqlConnection(
                    connectionString
                )
            )
            {
                connection.Open();

                Console.WriteLine(
                    "Database connected."
                );


                // INSERT

                string insertQuery =
                    @"INSERT INTO Employees
                      (Name, Department, Salary)
                      VALUES
                      (@Name, @Department, @Salary)";


                using (
                    Microsoft.Data.SqlClient.SqlCommand command =
                    new Microsoft.Data.SqlClient.SqlCommand(
                        insertQuery,
                        connection
                    )
                )
                {
                    command.Parameters.AddWithValue(
                        "@Name",
                        "John"
                    );

                    command.Parameters.AddWithValue(
                        "@Department",
                        "IT"
                    );

                    command.Parameters.AddWithValue(
                        "@Salary",
                        30000
                    );

                    command.ExecuteNonQuery();
                }


                // READ

                string selectQuery =
                    "SELECT * FROM Employees";


                using (
                    Microsoft.Data.SqlClient.SqlCommand command =
                    new Microsoft.Data.SqlClient.SqlCommand(
                        selectQuery,
                        connection
                    )
                )
                {
                    using (
                        Microsoft.Data.SqlClient.SqlDataReader reader =
                        command.ExecuteReader()
                    )
                    {
                        while (reader.Read())
                        {
                            Console.WriteLine(
                                reader["Name"]
                            );
                        }
                    }
                }


                // UPDATE

                string updateQuery =
                    @"UPDATE Employees
                      SET Salary = @Salary
                      WHERE Name = @Name";


                using (
                    Microsoft.Data.SqlClient.SqlCommand command =
                    new Microsoft.Data.SqlClient.SqlCommand(
                        updateQuery,
                        connection
                    )
                )
                {
                    command.Parameters.AddWithValue(
                        "@Salary",
                        35000
                    );

                    command.Parameters.AddWithValue(
                        "@Name",
                        "John"
                    );

                    command.ExecuteNonQuery();
                }


                // DELETE

                string deleteQuery =
                    @"DELETE FROM Employees
                      WHERE Name = @Name";


                using (
                    Microsoft.Data.SqlClient.SqlCommand command =
                    new Microsoft.Data.SqlClient.SqlCommand(
                        deleteQuery,
                        connection
                    )
                )
                {
                    command.Parameters.AddWithValue(
                        "@Name",
                        "John"
                    );

                    command.ExecuteNonQuery();
                }


                Console.WriteLine(
                    "CRUD operations completed."
                );
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(
                "Database error: " + ex.Message
            );
        }


        Console.WriteLine();
    }
}


// ============================================================
// PERSON CLASS
// ============================================================

class Person(string name, int age)
{
    public string Name { get; set; } = name;

    public int Age { get; set; } = age;


    public void Display()
    {
        Console.WriteLine(
            $"Name: {Name}, Age: {Age}"
        );
    }
}


// ============================================================
// CAR CLASS
// ============================================================

class Car
{
    public string Make { get; set; }

    public string Model { get; set; }

    public int Year { get; set; }


    public Car()
    {
        Make = "Unknown";
        Model = "Unknown";
        Year = 0;
    }


    public Car(
        string make,
        string model,
        int year)
    {
        Make = make;
        Model = model;
        Year = year;
    }
}


// ============================================================
// ACCESS MODIFIER CLASS
// ============================================================

class AccessExample
{
    public string PublicValue =
        "Public value";


    private string PrivateValue =
        "Private value";


    protected string ProtectedValue =
        "Protected value";


    public void ShowPrivateValue()
    {
        Console.WriteLine(
            PrivateValue
        );
    }
}


class DerivedAccessExample
    : AccessExample
{
    public void ShowProtectedValue()
    {
        Console.WriteLine(
            ProtectedValue
        );
    }
}


// ============================================================
// PRODUCT CLASS
// ============================================================

class Product
{
    public string Name { get; set; }


    private double price;


    public double Price
    {
        get
        {
            return price;
        }

        set
        {
            if (value >= 0)
            {
                price = value;
            }
            else
            {
                Console.WriteLine(
                    "Price cannot be negative."
                );
            }
        }
    }
}


// ============================================================
// EMPLOYEE RECORD
// ============================================================

record Employee
{
    public string Name { get; init; }

    public int Age { get; init; }
}


// ============================================================
// SHAPE CLASSES
// ============================================================

class Shape
{
    public virtual void Draw()
    {
        Console.WriteLine(
            "Drawing shape."
        );
    }
}


class Circle : Shape
{
    public override void Draw()
    {
        Console.WriteLine(
            "Drawing circle."
        );
    }
}


class Rectangle : Shape
{
    public override void Draw()
    {
        Console.WriteLine(
            "Drawing rectangle."
        );
    }
}


// ============================================================
// ABSTRACT CLASS AND INTERFACE
// ============================================================

abstract class Vehicle
{
    public abstract void Drive();
}


interface IDrivable
{
    void Start();
}


class Car2 : Vehicle, IDrivable
{
    public override void Drive()
    {
        Console.WriteLine(
            "Car is driving."
        );
    }


    public void Start()
    {
        Console.WriteLine(
            "Car started."
        );
    }
}


// ============================================================
// CONTACT
// ============================================================

class Contact
{
    public string? Name { get; set; }

    public string? PhoneNumber { get; set; }
}


// ============================================================
// REQUIRED STUDENT
// ============================================================

class Student
{
    public required string Name { get; set; }

    public required int Age { get; set; }
}


// ============================================================
// ORDER
// ============================================================

class Order
{
    public int OrderId { get; set; }

    public string CustomerName { get; set; }

    public double TotalAmount { get; set; }
}


// ============================================================
// USER
// ============================================================

class User
{
    public string Name { get; set; }

    public int Age { get; set; }

    public string Email { get; set; }
}