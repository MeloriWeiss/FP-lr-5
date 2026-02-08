namespace Calculator

open System

module App =
    let add a b = a + b
    let subtract a b = a - b
    let multiply a b = a * b
    let divide a b = if b = 0.0 then failwith "Деление на ноль." else a / b
    let power a b = Math.Pow(a, b)
    let sqrt a = 
        if a < 0.0 then 
            failwith "Невозможно извлечь квадратный корень из отрицательного числа." 
        else 
            Math.Sqrt a
    let sinDeg a = Math.Sin (a * Math.PI / 180.0)
    let cosDeg a = Math.Cos (a * Math.PI / 180.0)
    let tanDeg a = Math.Tan (a * Math.PI / 180.0)

    let readNumber prompt =
        printf "%s" prompt
        let rec readLoop () =
            match Console.ReadLine() with
            | null -> failwith "Пустой ввод"
            | input ->
                match Double.TryParse(input) with
                | (true, number) -> number
                | (false, _) ->
                    printfn "Некорректный ввод. Попробуйте еще раз."
                    readLoop ()
        readLoop ()

    let rec calculator () =
        try
            printfn "Выберите операцию:"
            printfn "1. Сложение (+)"
            printfn "2. Вычитание (-)"
            printfn "3. Умножение (*)"
            printfn "4. Деление (/)"
            printfn "5. Возведение в степень (^)"
            printfn "6. Квадратный корень (√)"
            printfn "7. Синус (deg)"
            printfn "8. Косинус (deg)"
            printfn "9. Тангенс (deg)"
            printf "Введите номер операции: "
            let choice = Console.ReadLine().Trim()

            match choice with
            | "1" | "+" ->
                let a = readNumber "Введите первый операнд: "
                let b = readNumber "Введите второй операнд: "
                printfn "Результат: %f" (add a b)
            | "2" | "-" ->
                let a = readNumber "Введите первый операнд: "
                let b = readNumber "Введите второй операнд: "
                printfn "Результат: %f" (subtract a b)
            | "3" | "*" ->
                let a = readNumber "Введите первый операнд: "
                let b = readNumber "Введите второй операнд: "
                printfn "Результат: %f" (multiply a b)
            | "4" | "/" ->
                let a = readNumber "Введите первый операнд: "
                let b = readNumber "Введите второй операнд: "
                try
                    printfn "Результат: %f" (divide a b)
                with
                    | :? Exception as e -> printfn "Ошибка: %s" e.Message
            | "5" | "^" ->
                let a = readNumber "Введите основание: "
                let b = readNumber "Введите показатель степени: "
                printfn "Результат: %f" (power a b)
            | "6" | "√" ->
                let a = readNumber "Введите число: "
                try
                    printfn "Результат: %f" (sqrt a)
                with
                    | :? Exception as e -> printfn "Ошибка: %s" e.Message
            | "7" | "sin" ->
                let a = readNumber "Введите угол в градусах: "
                printfn "Синус: %f" (sinDeg a)
            | "8" | "cos" ->
                let a = readNumber "Введите угол в градусах: "
                printfn "Косинус: %f" (cosDeg a)
            | "9" | "tan" ->
                let a = readNumber "Введите угол в градусах: "
                printfn "Тангенс: %f" (tanDeg a)
            | _ ->
                printfn "Некорректный выбор операции."

            printf "Хотите продолжить? (да/нет): "
            match Console.ReadLine().Trim().ToLower() with
            | "да" | "д" | "yes" | "y" -> calculator ()
            | _ -> printfn "Завершение программы."
        with
        | ex ->
            printfn "Произошла ошибка: %s" ex.Message
            calculator ()

    calculator()