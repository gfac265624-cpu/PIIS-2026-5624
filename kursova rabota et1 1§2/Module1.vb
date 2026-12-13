Module Module1

    '1. Главна процедура на програмата за Етап 1
    Sub Main()
        '2. Деклариране на размерите M и N и двумерния масив Y от тип Double
        Dim M As Integer
        Dim N As Integer
        Dim Y(,) As Double

        '3. Въвеждане и проверка на брой редове M (по условие до 9 реда)
        Do
            Console.Write("M = ")
            M = Val(Console.ReadLine())
        Loop Until M > 1 And M <= 9

        '4. Въвеждане и проверка на брой стълбове N (по условие до 5 стълба)
        Do
            Console.Write("N = ")
            N = Val(Console.ReadLine())
        Loop Until N > 1 And N <= 5

        '5. Предеклариране на матрицата Y с реалните размери M и N
        ReDim Y(M, N)

        '6. Деклариране на индексни променливи за редове и стълбове
        Dim i As Integer
        Dim j As Integer

        '7. Въвеждане на елементите на матрицата Y от клавиатурата
        For i = 1 To M
            For j = 1 To N
                Console.Write("Y(" & i & "," & j & ") = ")
                Y(i, j) = Val(Console.ReadLine())
            Next
        Next

        '8. Задаване на начални стойности за минимум, максимум и произведение на положителните
        Dim min As Double = Y(1, 1)
        Dim max As Double = Y(1, 1)
        Dim prod As Double = 1

        '9. Подусловие 1: обхождане на матрицата за намиране на min, max и произведението
        For i = 1 To M
            For j = 1 To N
                If Y(i, j) < min Then
                    min = Y(i, j)
                End If
                If Y(i, j) > max Then
                    max = Y(i, j)
                End If
                If Y(i, j) > 0 Then
                    prod = prod * Y(i, j)
                End If
            Next
        Next

        '10. Извеждане на получените резултати от подусловие 1
        Console.WriteLine("Min = " & min)
        Console.WriteLine("Max = " & max)
        If prod > 0 Then
            Console.WriteLine("Proizvedenie na polojitelnite = " & prod)
        Else
            Console.WriteLine("Nqma polojitelni elementi za proizvedenie.")
        End If


        '11. Подусловие 2: проверка дали броят на стълбовете N е четен
        If N Mod 2 = 0 Then
            '12. Изчисляване на сумата и средното аритметично Avg на всички елементи
            Dim S As Double = 0
            Dim Avg As Double
            For i = 1 To M
                For j = 1 To N
                    S = S + Y(i, j)
                Next
            Next
            Avg = S / (M * N)
            Console.WriteLine("Sredno aritmetichno Avg = " & Avg)

            '13. Промяна на лявата половина (умножение по Avg) и дясната половина (деление на Avg)
            For i = 1 To M
                For j = 1 To N
                    If j <= N / 2 Then
                        Y(i, j) = Y(i, j) * Avg
                    Else
                        If Avg <> 0 Then
                            Y(i, j) = Y(i, j) / Avg
                        End If
                    End If
                Next
            Next

            '14. Извеждане на променената матрица на екрана
            Console.WriteLine("Promenenata matrica e:")
            For i = 1 To M
                For j = 1 To N
                    Console.Write(Y(i, j) & " ")
                Next
                Console.WriteLine()
            Next
        End If

        Console.ReadKey()
    End Sub

End Module