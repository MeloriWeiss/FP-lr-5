namespace MathLibrary

module Operations =
    // Разработайте набор чистых функций для выполнения общих математических операций:
    // Функция, которая принимает два числа и возвращает их сумму.

    let add x y = x + y

    // Функция, которая принимает два числа и возвращает их разность.

    let subtract x y = x - y

    // Функция, которая принимает два числа и возвращает их произведение.

    let multiply x y = x * y

    // Функция, которая принимает два числа и возвращает результат деления.
    let divide x y = x / y

    // Каррированные функции для получения специализированных функций

    let addTwo = add 2
    let subtractFive = subtract 5
    let multiplyByTen = multiply 10

    // поделим сначала 1 на переданный аргумент, затем передадим результат с помощью оператора >> в следующую анонимную функцию,
    // в которой поделим результат на 4
    let divideByFour = divide 1.0 >> (fun x -> divide x 4.0)

    // Напишите рекурсивную функцию для вычисления факториала числа.
    let rec factorial n =
        if n <= 1 then 1 else n * factorial (n - 1)


    printfn $"{add 3 4}"
    printfn $"{factorial 5}"
    printfn $"{addTwo 5}"
    printfn $"{subtractFive 10}"
    printfn $"{multiplyByTen 10}"
    printfn $"{divideByFour 10}"
