


// Book book1 = new Book("Чистый код", "Роберт Мартин", 2008);
// Console.WriteLine(book1.GetInfo());
// Console.WriteLine($"Недавно издана: {book1.IsPublishedRecently()}");
// Book book2 = new Book("C# в действии", "Джон Скит", 2019);
// Console.WriteLine(book2.GetInfo());
// Console.WriteLine($"Недавно издана: {book2.IsPublishedRecently()}");
// +++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
// 2)

Console.Write("Введите радиус окружности: ");
        double inputRadius = Convert.ToDouble(Console.ReadLine());

        Circle circle = new Circle(inputRadius);

        Console.WriteLine($"Площадь: {circle.GetArea()}");
        Console.WriteLine($"Диаметр: {circle.GetDiameter()}");
        Console.WriteLine($"Длина окружности: {circle.GetCircumference()}");


















// +++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++

// var student = new Student(
//     Convert.ToInt32(Console.ReadLine()),
//     Console.ReadLine(),
//     Convert.ToInt32(Console.ReadLine()),
//     Convert.ToDouble(Console.ReadLine())
// );

// Console.WriteLine(student.GetInfo());
// Console.WriteLine("Отличник: " + student.IsExcellentStudent());

// ++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
// while (true)
// {
//     Console.Write("Введите операцию (+, -, *, /) или exit для выхода: ");
//     string op = Console.ReadLine();

//     if (op == "exit")
//     {
//         break;
//     }

//     Console.Write("Введите первое число: ");
//     double firstNum = Convert.ToDouble(Console.ReadLine());

//     Console.Write("Введите второе число: ");
//     double secondNum = Convert.ToDouble(Console.ReadLine());

//     Calculator calc = new Calculator(firstNum, secondNum);

//     switch (op)
//     {
//         case "+":
//             Console.WriteLine("Результат: " + calc.Sum());
//             break;
//         case "-":
//             Console.WriteLine("Результат: " + calc.Subtract());
//             break;
//         case "*":
//             Console.WriteLine("Результат: " + calc.Multiplication());
//             break;
//         case "/":
//             if (secondNum != 0)
//             {
//                 Console.WriteLine("Результат: " + calc.Division());
//             }
//             else
//             {
//                 calc.Division();
//             }
//             break;
//         default:
//             Console.WriteLine("Неизвестная операция!");
//             break;
//     }
// }

// ++++++++++++++++++++++++++++++++++++++++++++++++++++++++++














































// new homework

// 1)+++++++++++++++++++++++++++++++++++++
// Rectangle rect = new Rectangle();
// rect.Width = 5;
// rect.Height = 10;
// rect.Color = "Blue";

// Console.WriteLine("Color: " + rect.Color);
// Console.WriteLine("Area: " + rect.GetArea());
// Console.WriteLine("Perimeter: " + rect.GetPerimeter());

// 2)++++++++++++++++++++++++++++++++++++++++++++++++++++++

// User user = new User();
// user.FirstName = "Абдулло";
// user.LastName = "Абдуллоев";
// user.Username = "abdullo";
// user.Password = "12345";

// user.Login("abdullo", "12345");
// Console.WriteLine(user.GetFullInfo());

// user.Logout();
// Console.WriteLine(user.GetFullInfo());


// 3)++++++++++++++++++++++++++++++++++++++++



// Author a3 = new Author("Абдулло", 28, "Таджикистан");
// a3.CelebrateBirthday();
// a3.Introduce();
// Console.WriteLine("Возраст после дня рождения: " + a3.GetAge());



















// 1)+++++++++++++++++++++++++++++++++++++++++
// Person person = new Person();
// person.FirstName = "Shahrom";
// person.LastName = "Sharipov";
// person.Age = 26;
// person.Address = "Dushanbe";

// Console.WriteLine($"My name is {person.GetFullName()}");
// Console.WriteLine($"My birth year is {person.GetBirthYear()}.");


// 2)+++++++++++++++++++++++++++++++++++++++++++++++++++++++
// Rectangle rect = new Rectangle();
// rect.Width = 7;
// rect.Height = 5;

// Console.WriteLine($"Area = {rect.GetArea()}");

// 3)+++++++++++++++++++++++++++++++++++++++++++++++

// Student[] students = new Student[]
// {
//     new Student
//     {
//         Name = "Shahrom Sharipov",
//         GradeLevel = 9,
//         Scores = new int[] { 80, 80, 80, 80 }
//     },
//     new Student
//     {
//         Name = "Abdulloh Abdulloev",
//         GradeLevel = 10,
//         Scores = new int[] { 65, 68, 66, 69 }
//     },
//     new Student
//     {
//         Name = "Nurullo Sulaymonov",
//         GradeLevel = 11,
//         Scores = new int[] { 95, 95, 95, 95 }
//     },
//     new Student
//     {
//         Name = "Alijoni Zabiri",
//         GradeLevel = 11,
//         Scores = new int[] { 90, 90, 90, 90 }
//     },
//     new Student
//     {
//         Name = "Olimjon Tojiev",
//         GradeLevel = 9,
//         Scores = new int[] { 85, 85, 85, 85 }
//     }
// };

// foreach (Student student in students)
// {
//     double avg = student.GetAverage();

//     if (avg > 85)
//     {
//         Console.WriteLine($"Congratulations {student.Name} on achieving a great average score ({avg:F1}) in grade {student.GradeLevel}!");
//         Console.WriteLine("Keep up the good work!");
//     }
//     else if (avg < 70)
//     {
//         Console.WriteLine($"{student.Name}, if you're having difficulties with your studies, don't hesitate to seek help. Your current average score is {avg:F1} in grade {student.GradeLevel}.");
//     }
//     else
//     {
//         Console.WriteLine($"Good job, {student.Name}! Your average score is {avg:F1} in grade {student.GradeLevel}.");
//         Console.WriteLine("Keep working hard for even better results!");
//     }

//     Console.WriteLine("------------------------------------------------");
// }


// 4)++++++++++++++++++++++++++++++++++++++++++++++++++

// Car car = new Car("Toyota", "Camry", 2022);

// Console.WriteLine($"Make: {car.Make}");
// Console.WriteLine($"Model: {car.Model}");
// Console.WriteLine($"Year: {car.Year}");
// Console.WriteLine($"Mileage: {car.Mileage} miles");
// Console.WriteLine($"Fuel level: {car.Fuel} gallons");
// Console.WriteLine();

// car.AddFuel(15);
// car.Drive(100);
// car.AddFuel(10);

// Console.WriteLine();
// Console.WriteLine("After the trip and refueling:");
// Console.WriteLine($"Mileage: {car.Mileage} miles");
// Console.WriteLine($"Fuel level: {car.Fuel} gallons");

// 5)+++++++++++++++++++++++++++++++++++++++++++++++++++++++++
// BankAccount acc1 = new BankAccount("Али", "111", 15000m, "Сберегательный");
// BankAccount acc2 = new BankAccount("Мунира", "222", 5000m, "Текущий");
// BankAccount acc3 = new BankAccount("Рустам", "333", 8000m, "Бизнес");

// // 2. Пополняем один из счетов и выводим новый баланс
// acc1.Deposit(2000m);

// // 3. Снимаем деньги с другого счёта и проверяем, хватает ли средств
// acc2.Withdraw(3000m);
// acc2.Withdraw(10000m); // проверка случая, когда средств не хватает

// // 4. Переводим средства от одного владельца другому
// acc1.TransferTo(acc2, 7000m);

// // 5. Выводим выписку по каждому счёту
// Console.WriteLine("\n--- Выписки по счетам ---");
// acc1.PrintStatement();
// acc2.PrintStatement();
// acc3.PrintStatement();

// 6)++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
// using System.Collections.Generic;

// Product p1 = new Product("Ноутбук", 50000m, 5);
// Product p2 = new Product("Мышка", 1500m, 15);
// Product p3 = new Product("Книга", 800m, 20);
// Product p4 = new Product("Футболка", 1200m, 10);
// Product p5 = new Product("Чайник", 2500m, 8);

// Product[] catalog = new Product[] { p1, p2, p3, p4, p5 };

// // 3. Выводим список всех товаров и их стоимость
// Console.WriteLine("Список всех товаров:");
// foreach (Product p in catalog)
// {
//     Console.WriteLine($"- {p.Name}: {p.Price} (в наличии: {p.Stock})");
// }
// Console.WriteLine();

// // 2. Создаём заказ и включаем 3 разных товара
// Order order = new Order();
// order.AddProduct(p1, 1);
// order.AddProduct(p3, 2);
// order.AddProduct(p5, 1);

// Console.WriteLine("Чек после добавления 3 товаров:");
// order.PrintReceipt();
// Console.WriteLine();

// // 4. Удаляем один товар из заказа
// order.RemoveProduct(p3);

// // 5. Выводим чек: итоговая сумма, количество, список товаров
// Console.WriteLine("Чек после удаления товара:");
// order.PrintReceipt();

// 7)+++++++++++++++++++++++++++++++++++++++++++++++++++++++

// using System.Collections.Generic;

// BusRoute route = new BusRoute();
// route.SetRouteName("37", 4);

// // 1. Создаём маршрут №37 с 5 остановками
// route.AddStop("Центр");
// route.AddStop("Базар");
// route.AddStop("Университет");
// route.AddStop("Парк");
// route.AddStop("Вокзал");

// // 2. Добавляем ещё одну остановку в конец маршрута
// route.AddStop("Больница");

// // 3. Вычисляем общее время маршрута
// int totalTime = route.GetTotalTime();
// Console.WriteLine($"Общее время маршрута: {totalTime} минут");

// // 4. Находим следующую остановку после заданной
// string nextStop = route.GetNextStop("Базар");
// Console.WriteLine($"Следующая остановка: {nextStop}");

// // 5. Удаляем остановку и выводим обновлённый маршрут
// route.RemoveStop("Парк");
// Console.WriteLine("\nОбновлённый маршрут:");
// route.PrintRoute();

// 8)+++++++++++++++++++++++++++++++++++++++++++++++++++++++++
// using System.Collections.Generic;

// Hotel hotel = new Hotel();

// // 1. Создаём отель с 6 комнатами разных типов и цен
// hotel.AddRoom(new Room(101, "Стандарт", 1200));
// hotel.AddRoom(new Room(102, "Люкс", 2500));
// hotel.AddRoom(new Room(103, "Стандарт", 1200));
// hotel.AddRoom(new Room(201, "Полулюкс", 1800));
// hotel.AddRoom(new Room(202, "Люкс", 2600));
// hotel.AddRoom(new Room(301, "Семейный", 3200));

// // 2. Бронируем 3 комнаты и выводим список занятых комнат
// hotel.BookRoom(101);
// hotel.BookRoom(102);
// hotel.BookRoom(201);

// Console.WriteLine("\nЗанятые комнаты:");
// foreach (Room room in hotel.Rooms)
// {
//     if (room.IsBooked)
//     {
//         Console.WriteLine($"Комната {room.Number} ({room.Type}) — {room.Price}");
//     }
// }

// // 3. Отменяем одну из броней
// Console.WriteLine();
// hotel.CancelBooking(102);

// // 4. Показываем список доступных комнат
// Console.WriteLine("\nДоступные комнаты:");
// List<Room> availableRooms = hotel.ShowAvailableRooms();
// foreach (Room room in availableRooms)
// {
//     Console.WriteLine($"Комната {room.Number} ({room.Type}) — {room.Price}");
// }

// // 5. Подсчитываем общий доход от уже забронированных комнат
// Console.WriteLine();
// hotel.TotalBookedIncome();


// 9)+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
// using System.Collections.Generic;

// Movie m1 = new Movie();
// m1.SetMovieName("Интерстеллар", "Фантастика", 180, 0);

// Movie m2 = new Movie();
// m2.SetMovieName("Побег из Шоушенка", "Драма", 142, 0);

// Movie m3 = new Movie();
// m3.SetMovieName("Один дома", "Комедия", 103, 0);

// Movie m4 = new Movie();
// m4.SetMovieName("Безумный Макс", "Боевик", 120, 0);

// Movie m5 = new Movie();
// m5.SetMovieName("Матрица", "Фантастика", 136, 0);

// List<Movie> catalog = new List<Movie> { m1, m2, m3, m4, m5 };

// User user = new User("Самира");

// // 2. Пользователь смотрит 3 фильма
// user.WatchMovie(m1);
// user.WatchMovie(m2);
// user.WatchMovie(m4);

// // 3. Пользователь ставит рейтинг каждому фильму
// user.RateMovie(m1, 9.5);
// user.RateMovie(m2, 9.0);
// user.RateMovie(m4, 8.0);

// // 4. Выводим список просмотренных фильмов с оценками
// Console.WriteLine($"Просмотренные фильмы пользователя {user.Name}:");
// List<Movie> history = user.GetWatchHistory();
// foreach (Movie movie in history)
// {
//     Console.WriteLine($"- {movie.Title} ({movie.Genre}, {movie.Duration} мин) — оценка: {movie.Rating}");
// }

// // 5. Показываем среднюю оценку по всем фильмам
// Console.WriteLine();
// user.GetAverageRating();























// 1)
// int n = Convert.ToInt32(Console.ReadLine());
// int[] b = new int[n];

// for (int i = 0; i < n; i++)
// {

//     b[i] = Convert.ToInt32(Console.ReadLine());
// }

// int count = 0;

// for (int i = 1; i < b.Length; i++)
// {
//     if (b[i] > b[0])
//     {
//         count++;
//     }
// }

// Console.WriteLine(count);

// +++++++++++++++++++++++++++++++++++++++++++++++++++
// 2)

//  int n=Convert.ToInt32(Console.ReadLine());
// int[]a=new int[n];
// for (int i=0;i<a.Length;i++)
// {
//     a[i]=Convert.ToInt32(Console.ReadLine());
// }
// for (int i=0;i<a.Length;i++)
// {
//     if (a[i]<0)
//     {
//     a[i]=-a[i];
//     }
// }
// for (int i=0;i<a.Length;i++)
// {
//     Console.Write(a[i] + " ");
// }

// 3)++++++++++++++++++++++++++++++++++++++++++++++++++
// int n = Convert.ToInt32(Console.ReadLine());

// int[] a = new int[n];
// for (int i = 0; i < n; i++)
// {
//      a[i]=Convert.ToInt32(Console.ReadLine());

// }

// int max = a[0];//9>7
// int maxx=0;
// for (int i = n-1; i >= 1; i--)
// {
//     if(a[i]>=max)
//     {
//         max=a[i];
//         maxx=i;
//     }
// }

// System.Console.WriteLine(maxx);

// 4)+++++++++++++++++++++++++++++++++++++++++++++++++++++++
// int n = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int[n];

// for (int i = 0; i < n; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }

// int temp = arr[0]; 
// arr[0] = arr[n - 1];
// arr[n - 1] = temp;

// for (int i = 0; i < arr.Length; i++)
// {
//     Console.Write(arr[i] + " ");
// }

// 5)+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++



// --------------------------------------------------------------------
// int n = Convert.ToInt32(Console.ReadLine());
// int[] a = new int[n];
// for (int i = 0; i < n; i++)
// {
//     a[i] = Convert.ToInt32(Console.ReadLine());

// }
// int kol = 1;
// for (int i = 1; i < a.Length; i++)
// {
//     if (a[i] != a[i - 1])
//     {
//         kol++;
//     }
// }
// Console.Write(kol);

// -----------------------------------------------------------

