// Задание 1.1
// for (int i = 10; i > 0; i--) {
//     Console.WriteLine(i);
// }

// Задание 1.2
// for (int i = 2; i <= 50; i+=2) {
//     Console.WriteLine(i);
// }


// Задание 2
// int sum3 = 0;
// int count7 = 0;
// for (int i = 1; i <= 100; i++) {
//     if (i % 3 == 0) {
//        sum3+= i; 
//     }

//     if (i % 7 == 0) {
//         count7++;
//     }
// }

// Console.WriteLine($"сумма кратных 3 равна: {sum3}");
// Console.WriteLine($"количество кратных 7 равно {count7}");

// Задание 3
// int number = Convert.ToInt32(Console.ReadLine());
// int positive = 0;
// int negative = 0;

// while (number != 0) {
//     if (number > 0) {
//         positive++;
//     }
//     else {
//         negative++;  
//     }
//     number = Convert.ToInt32(Console.ReadLine());
// }

// Console.WriteLine($"Введено положительных цифр {positive}");
// Console.WriteLine($"Введено отрицательных цифр {negative}");


// Задание 4
// string password;
// bool is_register = false;
// for  (int i = 1; i <= 3; i++) {
//     Console.Write("Введите пароль: ");
//     password = Console.ReadLine();

//     if (password == "qwerty") {
//         is_register = true;
//         break;
//     }
// }

// if (is_register) {
//     Console.WriteLine("Доступ разрешён");
// }
// else {
//     Console.WriteLine("Доступ заблокирован");
// }

// Задание 5
// Console.Write("Введите число (от 1 до 9): ");
// int number = int.Parse(Console.ReadLine());
// for (int i = 1; i <= 10; i++) {
//    Console.WriteLine($"{number} x {i} = {number * i}");
// }

// Задание 6
// for (int i = 1; i <= 30; i++) {
//     if (i % 3 == 0) {
//        continue; 
//     }
//     if (i > 20 && i % 10 == 0) {
//         break;
//     }
//     Console.WriteLine(i);
// }


// Угадай число
Random random = new Random();
int secret = random.Next(50);
int count_try = 1;
do {
    Console.Write("Введите число (0 - 50): ");
    int number = int.Parse(Console.ReadLine());
    
    if (number == secret) {
        Console.WriteLine($"Победа! Попыток: {count_try}");
        break;
    }

    if (number > secret) {
        Console.WriteLine("Загаданное число меньше");
    }
    else {
        Console.WriteLine("Загаданное число больше");
    }

    count_try++;
    
} while (count_try <= 5);

if (count_try > 5) {
    Console.WriteLine($"Вы проиграли, число было {secret}");
}

// Дополнительное задание 
// Console.Write("Введите число: ");
// int number = int.Parse(Console.ReadLine());
// int sum = 0;
// int count = 0;
// while (number > 0) {
//     sum += number % 10;
//     count ++;
//     number /= 10;
// }

// Console.WriteLine($"Сумма цифр: {sum}");
// Console.WriteLine($"Колличество цифр: {count}");



