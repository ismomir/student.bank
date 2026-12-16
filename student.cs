// public class Book
// {
//     public string Title { get; set; }
//     public string Author { get; set; }
//     public int Year { get; set; }

//     public Book(string title, string author, int year)
//     {
//         Title = title;
//         Author = author;
//         Year = year;
//     }

//     public string GetInfo()
//     {
//         return $"Название: {Title}, Автор: {Author}, Год: {Year}";
//     }

//     public bool IsPublishedRecently()
//     {
//         if (Year > 2010)
//         {
//             return true;
//         }
//         else
//         {
//             return false;
//         }
//     }
// }
// +++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++

// 2)
class Circle
{
    private double radius;
    private double PI = 3.14159;

    // Конструктор с параметром
    public Circle(double radius)
    {
        this.radius = radius;
    }

    // Конструктор без параметров
    public Circle()
    {
        radius = 0.0;
    }

    // Метод для установки значения поля radius
    public void SetRadius(double radius)
    {
        this.radius = radius;
    }

    // Метод для получения значения поля radius
    public double GetRadius()
    {
        return radius;
    }

    // Площадь окружности
    public double GetArea()
    {
        return PI * radius * radius;
    }

    // Диаметр окружности
    public double GetDiameter()
    {
        return radius * 2;
    }

    // Длина окружности
    public double GetCircumference()
    {
        return 2 * PI * radius;
    }
}






















// ++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
// public class Student
// {
//     public int Id { get; set; }
//     public string Name { get; set; }
//     public int Age { get; set; }
//     public double Avarage { get; set; }

// public Student(int id, string name, int age, double averageGrade)
//     {
//         Id = id;
//         Name = name;
//         Age = age;
//         Avarage = averageGrade;
//     }
// public string GetInfo()
//     {
//         return $"Id={Id}; Name: {Name}, Age: {Age}, Average Grade: {Avarage}";
//     }
// public bool IsExcellentStudent()
//     {
//         return Avarage > 4.0;
//     }
// }


// +++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
// public class Calculator
// {
//     public double FirstNum { get; set; }
//     public double SecondNum { get; set; }

//     public Calculator(double firstNum, double secondNum)
//     {
//         FirstNum = firstNum;
//         SecondNum = secondNum;
//     }
// public double Sum()
//     {
//         return FirstNum + SecondNum;
//     }

//     public double Subtract()
//     {
//         return FirstNum - SecondNum;
//     }

//     public double Multiplication()
//     {
//         return FirstNum * SecondNum;
//     }

//     public double Division()
//     {
//         if (SecondNum == 0)
//         {
//             Console.WriteLine("На ноль делить нельзя!");
//             return 0;
//         }
//         return FirstNum / SecondNum;
//     }
// }

// +++++++++++++++++++++++++++++++++++++++++++++++++++++++
















































// // new homework

// // 1)++++++++++++++++++++++++++++++++++++++++++
// public class Rectangle
// {
//     public int Width { get; set; }
//     public int Height { get; set; }
//     public string Color { get; set; }

// public int GetArea()
//     {
//         return Width * Height;
//     }

// public int GetPerimeter()
//     {
//         return 2 * (Width + Height);
//     }
// }

// 2)++++++++++++++++++++++++++++++++++++++++
// public class User
// {
//     public string FirstName { get; set; }
//     public string LastName { get; set; }
//     public string Username { get; set; }
//     public string Password { get; set; }
//     public bool IsLoggedIn { get; set; }

// public void Login(string username, string password)
//     {
//         if (username == Username && password == Password)
//         {
//             IsLoggedIn = true;
//             Console.WriteLine("Пользователь успешно зарегистрирован");
//         }
//         else
//         {
//             Console.WriteLine("Ваш пароль или имя неверны");
//         }
//     }
// public void Logout()
//     {
//         IsLoggedIn = false;
//     }

// public string GetFullInfo()
//     {
//         return FirstName + " " + LastName + " - " + IsLoggedIn.ToString().ToLower();
//     }
// }


// 3)+++++++++++++++++++++++++++++++++++++++++++


// public class Author
// {
//     private string name;
//     private int age;
//     private string nationality;

//     public string Name
//     {
//         get { return name; }
//         set { name = value; }
//     }

//     public int Age
//     {
//         get { return age; }
//         set { age = value; }
//     }

//     public string Nationality
//     {
//         get { return nationality; }
//         set { nationality = value; }
//     }

// public Author() {}
    



//     public Author(string name, int age, string nationality)
//     {
//         this.name = name;
//         this.age = age;
//         this.nationality = nationality;
//     }

// public string GetName()
//     {
//         return name;
//     }

//     public int GetAge()
//     {
//         return age;
//     }

//     public string GetNationality()
//     {
//         return nationality;
//     }

//     public void Introduce()
//     {
//         Console.WriteLine($"Меня зовут {name}. Мне {age} лет. Я из {nationality}.");
//     }

//     public void CelebrateBirthday()
//     {
//         age++;
//     }
// }



























// 1)+++++++++++++++++++++++++++++++
// class Person
// {
//     public string FirstName = "";
//     public string LastName = "";
//     public int Age;
//     public string Address = "";

//     public string GetFullName()
//     {
//         return $"{FirstName} {LastName}";
//     }

//     public int GetBirthYear()
//     {
//         return 2026 - Age;
//     }
// }

// 2)++++++++++++++++++++++++++++++++++++++++

// class Rectangle
// {
//     public double Width;
//     public double Height;

//     public double GetArea()
//     {
//         return Width * Height;
//     }
// }

// 3)++++++++++++++++++++++++++++++++++++++++++++++++
// class Student
// {
//     public string Name = "";
//     public int GradeLevel;
//     public int[] Scores = new int[0];

//     public double GetAverage()
//     {
//         if (Scores.Length == 0)
//         {
//             return 0;
//         }

//         int sum = 0;
//         foreach (int score in Scores)
//         {
//             sum += score;
//         }

//         return (double)sum / Scores.Length;
//     }
// }

// 4)+++++++++++++++++++++++++++++++++++++++++++++++++++++++

// class Car
// {
//     public string Make;
//     public string Model;
//     public int Year;
//     public double Mileage;
//     public double Fuel;

//     public Car(string make, string model, int year)
//     {
//         Make = make;
//         Model = model;
//         Year = year;
//         Mileage = 0;
//         Fuel = 0;
//     }

//     public void Drive(double miles)
//     {
//         // Например, расход 0.1 галлона на 1 милю (100 миль = 10 галлонов)
//         double fuelNeeded = miles * 0.1;

//         if (Fuel < fuelNeeded)
//         {
//             Console.WriteLine("Not enough fuel to drive. Please refuel!");
//         }
//         else
//         {
//             Fuel -= fuelNeeded;
//             Mileage += miles;
//             Console.WriteLine($"You have driven {miles} miles. Current mileage: {Mileage} miles. Remaining fuel: {Fuel} gallons.");
//         }
//     }

//     public void AddFuel(double gallons)
//     {
//         Fuel += gallons;
//         Console.WriteLine($"Added {gallons} gallons of fuel. Current fuel level: {Fuel} gallons.");
//     }
// }

// 5)++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++

// class BankAccount
// {
//     public string Owner;
//     public string AccountNumber;
//     public decimal Balance;
//     public string AccountType;

//     public BankAccount(string owner, string accountNumber, decimal balance, string accountType)
//     {
//         Owner = owner;
//         AccountNumber = accountNumber;
//         Balance = balance;
//         AccountType = accountType;
//     }

//     public void Deposit(decimal amount)
//     {
//         if (amount <= 0)
//         {
//             Console.WriteLine("Сумма пополнения должна быть больше 0.");
//             return;
//         }

//         Balance += amount;
//         Console.WriteLine($"{Owner} пополнил счёт на {amount}. Новый баланс: {Balance}");
//     }

//     public void Withdraw(decimal amount)
//     {
//         if (amount <= 0)
//         {
//             Console.WriteLine("Сумма снятия должна быть больше 0.");
//             return;
//         }

//         if (Balance < amount)
//         {
//             Console.WriteLine($"Недостаточно средств на счёте {Owner}. Текущий баланс: {Balance}");
//         }
//         else
//         {
//             Balance -= amount;
//             Console.WriteLine($"{Owner} снял со счёта {amount}. Новый баланс: {Balance}");
//         }
//     }

//     public void TransferTo(BankAccount target, decimal amount)
//     {
//         if (amount <= 0)
//         {
//             Console.WriteLine("Сумма перевода должна быть больше 0.");
//             return;
//         }

//         if (Balance < amount)
//         {
//             Console.WriteLine($"Недостаточно средств для перевода от {Owner} к {target.Owner}. Текущий баланс: {Balance}");
//         }
//         else
//         {
//             Balance -= amount;
//             target.Balance += amount;
//             Console.WriteLine($"Перевод: {amount} от {Owner} к {target.Owner}. Баланс: {Owner} — {Balance}, {target.Owner} — {target.Balance}");
//         }
//     }

//     public void PrintStatement()
//     {
//         Console.WriteLine($"Владелец: {Owner} | Счёт: {AccountNumber} | Тип счёта: {AccountType} | Баланс: {Balance}");
//     }
// }


// 6)+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++

// class Product
// {
//     public string Name;
//     public decimal Price;
//     public int Stock;

//     public Product(string name, decimal price, int stock)
//     {
//         Name = name;
//         Price = price;
//         Stock = stock;
//     }
// }

// class Order
// {
//     public Dictionary<Product, int> Items = new Dictionary<Product, int>();

//     public void AddProduct(Product product, int quantity)
//     {
//         if (quantity <= 0)
//         {
//             Console.WriteLine("Количество должно быть больше 0.");
//             return;
//         }

//         if (product.Stock < quantity)
//         {
//             Console.WriteLine($"Недостаточно товара \"{product.Name}\" на складе. Доступно: {product.Stock}");
//             return;
//         }

//         product.Stock -= quantity;

//         if (Items.ContainsKey(product))
//         {
//             Items[product] += quantity;
//         }
//         else
//         {
//             Items.Add(product, quantity);
//         }
//     }

//     public void RemoveProduct(Product product)
//     {
//         if (Items.ContainsKey(product))
//         {
//             int qty = Items[product];
//             product.Stock += qty;
//             Items.Remove(product);
//             Console.WriteLine($"Товар \"{product.Name}\" удалён из заказа.");
//         }
//         else
//         {
//             Console.WriteLine($"Товара \"{product.Name}\" нет в заказе.");
//         }
//     }

//     public decimal TotalPrice()
//     {
//         decimal total = 0;
//         foreach (KeyValuePair<Product, int> item in Items)
//         {
//             total += item.Key.Price * item.Value;
//         }
//         return total;
//     }

//     public int TotalQuantity()
//     {
//         int totalQty = 0;
//         foreach (KeyValuePair<Product, int> item in Items)
//         {
//             totalQty += item.Value;
//         }
//         return totalQty;
//     }

//     public void PrintReceipt()
//     {
//         Console.WriteLine("Чек:");
//         if (Items.Count == 0)
//         {
//             Console.WriteLine("Заказ пуст.");
//             Console.WriteLine("Общее количество товаров: 0");
//             Console.WriteLine("Общая сумма: 0");
//             return;
//         }

//         foreach (KeyValuePair<Product, int> item in Items)
//         {
//             decimal lineSum = item.Key.Price * item.Value;
//             Console.WriteLine($"{item.Value} x {item.Key.Name} = {lineSum}");
//         }

//         Console.WriteLine($"Общее количество товаров: {TotalQuantity()}");
//         Console.WriteLine($"Общая сумма: {TotalPrice()}");
//     }

//     public void ClearOrder()
//     {
//         foreach (KeyValuePair<Product, int> item in Items)
//         {
//             item.Key.Stock += item.Value;
//         }
//         Items.Clear();
//     }
// }

// 7)++++++++++++++++++++++++++++++++++++++++++++++++++

// class BusRoute
// {
//     public string RouteNumber = "";
//     public List<string> Stops = new List<string>();
//     public int TimeBetweenStops;

//     public void SetRouteName(string routename, int stops)
//     {
//         RouteNumber = routename;
//         TimeBetweenStops = stops;
//     }

//     public void AddStop(string stop)
//     {
//         Stops.Add(stop);
//     }

//     public int GetTotalTime()
//     {
//         if (Stops.Count <= 1)
//         {
//             return 0;
//         }

//         return (Stops.Count - 1) * TimeBetweenStops;
//     }

//     public string GetNextStop(string currentStop)
//     {
//         for (int i = 0; i < Stops.Count; i++)
//         {
//             if (Stops[i] == currentStop)
//             {
//                 if (i + 1 < Stops.Count)
//                 {
//                     return Stops[i + 1];
//                 }
//                 else
//                 {
//                     return "Это конечная остановка";
//                 }
//             }
//         }

//         return "Остановка не найдена";
//     }

//     public void RemoveStop(string stop)
//     {
//         if (Stops.Contains(stop))
//         {
//             Stops.Remove(stop);
//             Console.WriteLine($"Остановка \"{stop}\" удалена.");
//         }
//         else
//         {
//             Console.WriteLine($"Остановка \"{stop}\" не найдена.");
//         }
//     }

//     public void PrintRoute()
//     {
//         Console.WriteLine($"Маршрут №{RouteNumber} (время между остановками: {TimeBetweenStops} мин):");
//         for (int i = 0; i < Stops.Count; i++)
//         {
//             Console.WriteLine($"{i + 1}. {Stops[i]}");
//         }
//     }
// }

// 8)++++++++++++++++++++++++++++++++++++++++++++
// class Room
// {
//     public int Number;
//     public string Type;
//     public double Price;
//     public bool IsBooked;

//     public Room(int number, string type, double price)
//     {
//         Number = number;
//         Type = type;
//         Price = price;
//         IsBooked = false;
//     }
// }

// class Hotel
// {
//     public List<Room> Rooms = new List<Room>();

//     public void AddRoom(Room room)
//     {
//         Rooms.Add(room);
//     }

//     public void BookRoom(int number)
//     {
//         foreach (Room room in Rooms)
//         {
//             if (room.Number == number)
//             {
//                 if (!room.IsBooked)
//                 {
//                     room.IsBooked = true;
//                     Console.WriteLine($"Комната {number} успешно забронирована");
//                 }
//                 else
//                 {
//                     Console.WriteLine($"Комната {number} уже забронирована");
//                 }
//                 return;
//             }
//         }

//         Console.WriteLine($"Комната {number} не найдена");
//     }

//     public void CancelBooking(int number)
//     {
//         foreach (Room room in Rooms)
//         {
//             if (room.Number == number)
//             {
//                 if (room.IsBooked)
//                 {
//                     room.IsBooked = false;
//                     Console.WriteLine($"Бронь комнаты {number} отменена");
//                 }
//                 else
//                 {
//                     Console.WriteLine($"Комната {number} не была забронирована");
//                 }
//                 return;
//             }
//         }

//         Console.WriteLine($"Комната {number} не найдена");
//     }

//     public List<Room> ShowAvailableRooms()
//     {
//         List<Room> available = new List<Room>();
//         foreach (Room room in Rooms)
//         {
//             if (!room.IsBooked)
//             {
//                 available.Add(room);
//             }
//         }
//         return available;
//     }

//     public double TotalBookedIncome()
//     {
//         double total = 0;
//         foreach (Room room in Rooms)
//         {
//             if (room.IsBooked)
//             {
//                 total += room.Price;
//             }
//         }
//         Console.WriteLine($"Общий доход от бронирования: {total}");
//         return total;
//     }
// }

// 9)+++++++++++++++++++++++++++++++++++++++++
// class Movie
// {
//     public string Title = "";
//     public string Genre = "";
//     public int Duration;
//     public double Rating;

//     public void SetMovieName(string title, string genre, int duration, double rating)
//     {
//         Title = title;
//         Genre = genre;
//         Duration = duration;
//         Rating = rating;
//     }
// }

// class User
// {
//     public string Name;
//     public List<Movie> WatchedMovies = new List<Movie>();

//     public User(string name)
//     {
//         Name = name;
//     }

//     public void WatchMovie(Movie movie)
//     {
//         if (!WatchedMovies.Contains(movie))
//         {
//             WatchedMovies.Add(movie);
//         }
//         Console.WriteLine($"{Name} посмотрел(а) фильм \"{movie.Title}\".");
//     }

//     public List<Movie> GetWatchHistory()
//     {
//         return WatchedMovies;
//     }

//     public void RateMovie(Movie movie, double rating)
//     {
//         movie.Rating = rating;
//         Console.WriteLine($"Фильму \"{movie.Title}\" поставлена оценка: {rating}");
//     }

//     public List<Movie> RecommendByGenre(string genre)
//     {
//         List<Movie> recommendations = new List<Movie>();
//         foreach (Movie movie in WatchedMovies)
//         {
//             if (movie.Genre == genre)
//             {
//                 recommendations.Add(movie);
//             }
//         }
//         return recommendations;
//     }

//     public double GetAverageRating()
//     {
//         if (WatchedMovies.Count == 0)
//         {
//             Console.WriteLine("Средний рейтинг: 0");
//             return 0;
//         }

//         double sum = 0;
//         foreach (Movie movie in WatchedMovies)
//         {
//             sum += movie.Rating;
//         }

//         double avg = sum / WatchedMovies.Count;
//         Console.WriteLine($"Средний рейтинг: {avg:F1}");
//         return avg;
//     }
// }