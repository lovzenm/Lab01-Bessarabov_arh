// string myName = "Бессарабов Ярослав";
// string groupName = "ИСП-252";
// int courseNumber = 2;
// double averageGrade = 4.6;
// bool isBudget = true;

// Console.WriteLine("Знакомство");
// Console.WriteLine($"Студент: {myName}");
// Console.WriteLine($"Группа: {groupName}");
// Console.WriteLine($"Курс: {courseNumber}");
// Console.WriteLine($"Средний балл: {averageGrade}");
// Console.WriteLine($"Бюджетное место: {isBudget}");

// Console.WriteLine();
// Console.WriteLine("Ремонт: комната");
// double roomWidth = 3.5;
// double roomLength = 4.2;
// double roomArea = roomWidth * roomLength;
// double roomPerimeter = (roomWidth + roomLength) * 2;
// Console.WriteLine($"Ширина: {roomWidth} м, длина: {roomLength} м");
// Console.WriteLine($"Площадь: {roomArea} кв.м");
// Console.WriteLine($"Периметр: {roomPerimeter} м");

// Console.WriteLine();
// Console.WriteLine("Покупка ноутбука в рассрочку");
// int laptopPrice = 65000;
// int monthsCount = 12;
// double interestRate = 0.08;
// double totalWithInterest = laptopPrice * (1 + interestRate);
// double monthlyPayment = totalWithInterest / monthsCount;
// Console.WriteLine($"Цена ноутбука: {laptopPrice} руб.");
// Console.WriteLine($"Итого с процентами: {totalWithInterest} руб.");
// Console.WriteLine($"Платёж в месяц: {monthlyPayment} руб.");

// Console.WriteLine();
// Console.WriteLine("Внимание: деление int");
// int totalStudents = 25;
// int groupsCount = 4;
// int studentsPerGroupWrong = totalStudents / groupsCount;
// double studentsPerGroupCorrect = (double)totalStudents / groupsCount;
// Console.WriteLine($"25 / 4 как int: {studentsPerGroupWrong}");
// Console.WriteLine($"25 / 4 как double: {studentsPerGroupCorrect}");

// Console.WriteLine();
// Console.WriteLine("Способы собрать строку");
// string firstName = "Анна";
// string lastName = "Смирнова";
// // Способ 1: конкатенация через оператор +
// string fullNameConcat = firstName + " " + lastName;
// // Способ 2: интерполяция через $""
// string fullNameInterp = $"{firstName} {lastName}";
// // Способ 3: метод string.Concat
// string fullNameConcatMethod = string.Concat(firstName, " ", lastName);
// Console.WriteLine(fullNameConcat);
// Console.WriteLine(fullNameInterp);
// Console.WriteLine(fullNameConcatMethod);
// Console.WriteLine($"Все три строки равны: {fullNameConcat == fullNameInterp && fullNameInterp == fullNameConcatMethod}");

// Console.WriteLine();
// Console.WriteLine("Константы");
// const double VatRate = 0.20;
// const string CollegeName = "ВФ ВолГУ";
// double productPrice = 1000;
// double priceWithVat = productPrice * (1 + VatRate);
// Console.WriteLine($"Учебное заведение: {CollegeName}");
// Console.WriteLine($"Цена без НДС: {productPrice}, с НДС ({VatRate:P0}): {priceWithVat}");




// // Персональные данные студента для отображения в визитке
// string fullName = "Бессарабов Ярослав Павлович";
// string group = "ИСП-252";
// int course = 2;
// string specialty = "09.02.07";

// // Порог среднего балла для получения стипендии фиксирован положением
// const double ScholarshipThreshold = 4.0;

// // Расчёт среднего балла по трём работам (делим на 3.0, чтобы избежать целочисленного деления)
// int grade1 = 4;
// int grade2 = 4;
// int grade3 = 5;
// double averageGrade = (grade1 + grade2 + grade3) / 3.0;
// bool hasScholarship = averageGrade >= ScholarshipThreshold;

// // Расчёт оставшегося количества учебных недель в семестре
// int totalWeeks = 18;
// int passedWeeks = 2;
// int weeksLeft = totalWeeks - passedWeeks;

// Console.WriteLine("================================");
// Console.WriteLine("ВИЗИТНАЯ КАРТОЧКА СТУДЕНТА");
// Console.WriteLine("================================");
// Console.WriteLine($"ФИО: {fullName}");
// Console.WriteLine($"Группа: {group}");
// Console.WriteLine($"Курс: {course}");
// Console.WriteLine($"Специальность: {specialty}");
// Console.WriteLine();
// Console.WriteLine($"Средний балл за 3 работы: {averageGrade:F2}");
// Console.WriteLine($"Стипендия положена (>= {ScholarshipThreshold:F1}): {hasScholarship}");
// Console.WriteLine($"Учебных недель осталось в семестре: {weeksLeft}");
// Console.WriteLine("================================");

// Задание 1
// Console.WriteLine();
// Console.WriteLine("Финансовый мини-расчёт");
// const int MonthsInSemester = 4;
// int scholarship = 2500;
// int monthlyExpenses = 1800;
// int monthlyBalance = scholarship - monthlyExpenses;
// int semesterBalance = monthlyBalance * MonthsInSemester;
// Console.WriteLine($"Стипендия: {scholarship} руб., расходы: {monthlyExpenses} руб.");
// Console.WriteLine($"Остаток за месяц: {monthlyBalance} руб.");
// Console.WriteLine($"Остаток за семестр ({MonthsInSemester} мес.): {semesterBalance} руб.");


// const double FahrenheitNumerator = 9;
// const double FahrenheitDenominator = 5;
// const double FahrenheitOffset = 32;
// const double KelvinOffset = 273.15;

// double celsius = 23.5;
// double fahrenheit = celsius * FahrenheitNumerator / FahrenheitDenominator + FahrenheitOffset;
// double kelvin = celsius + KelvinOffset;

// Console.WriteLine($"{celsius}°C = {fahrenheit}°F = {kelvin}K");

// Задание 3
// Console.WriteLine();
// int totalMinutes = 500;
// int minutesPerLesson = 45;
// int fullLessons = totalMinutes / minutesPerLesson;
// int remainingMinutes = totalMinutes % minutesPerLesson;
// Console.WriteLine($"{totalMinutes} минут = {fullLessons} полных занятий + {remainingMinutes} минут.");