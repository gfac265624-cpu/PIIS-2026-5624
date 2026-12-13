Module Module1
    'Etap 3
    'Процедура за четене на матрица от файл
    Sub ReadFile(ByRef X#(,), ByRef M%, ByRef N%)
        '1. Деклариране на променливи
        Dim i%, j%, filename$
        Dim f1 As Short
        '2. Входни данни
        Console.Write("Vuvedete directoriata na faila: ")
        filename = Console.ReadLine
        f1 = FreeFile()
        FileOpen(f1, filename, OpenMode.Input)
        Input(f1, M) : Input(f1, N)
        ReDim X(M, N)
        For i = 1 To M
            For j = 1 To N
                Input(f1, X(i, j))
            Next j
        Next i
        FileClose(f1)
    End Sub

    '4. Извеждане на матрицата
    Sub DisplayMatrix(ByVal TxtStr$, ByRef X(,) As Double, ByVal M%, ByVal N%)
        Dim i%, j%
        Console.WriteLine(TxtStr)
        For i = 1 To M
            For j = 1 To N
                Console.Write(X(i, j) & " ")
            Next
            Console.WriteLine()
        Next
    End Sub

    '5. Минимум на матрицата
    Function MinMatrix(ByRef X(,) As Double, ByVal M%, ByVal N%) As Double
        Dim i%, j%
        Dim Min#
        Min = X(1, 1)
        For i = 1 To M
            For j = 1 To N
                If X(i, j) < Min Then Min = X(i, j)
            Next
        Next
        MinMatrix = Min
    End Function

    '6. Максимум на матрицата
    Function MaxMatrix(ByRef X(,) As Double, ByVal M%, ByVal N%) As Double
        Dim i%, j%
        Dim Max#
        Max = X(1, 1)
        For i = 1 To M
            For j = 1 To N
                If X(i, j) > Max Then Max = X(i, j)
            Next
        Next
        MaxMatrix = Max
    End Function

    '7. Произведение на положителните елементи
    Function ProductMatrix(ByRef X(,) As Double, ByVal M%, ByVal N%) As Double
        Dim i%, j%
        Dim P#
        P = 1
        For i = 1 To M
            For j = 1 To N
                If X(i, j) > 0 Then P = P * X(i, j)
            Next
        Next
        ProductMatrix = P
    End Function

    '8. Средно аритметично на матрицата
    Function AvgMatrix(ByRef X(,) As Double, ByVal M%, ByVal N%) As Double
        Dim i%, j%
        Dim S#
        S = 0
        For i = 1 To M
            For j = 1 To N
                S = S + X(i, j)
            Next
        Next
        AvgMatrix = S / (M * N)
    End Function

    '9. Промяна на лява и дясна половина
    Sub ChangeMatrix(ByRef X(,) As Double, ByVal M%, ByVal N%, ByVal Avg#)
        Dim i%, j%
        For i = 1 To M
            For j = 1 To N
                If j <= N / 2 Then
                    X(i, j) = X(i, j) * Avg
                Else
                    If Avg <> 0 Then
                        X(i, j) = X(i, j) / Avg
                    End If
                End If
            Next
        Next
    End Sub

    '10. Главна част
    Sub Main()
        '11. Деклариране на променливи
        Dim M As Integer, N As Integer
        Dim Y(,) As Double

        '12. Въвеждане и изчисления по подусловие 1
        Call ReadFile(Y, M, N)
        Dim min#, max#, prod#
        Call DisplayMatrix("Originslnata matrica e:", Y, M, N)

        min = MinMatrix(Y, M, N)
        max = MaxMatrix(Y, M, N)
        prod = ProductMatrix(Y, M, N)

        Console.WriteLine("Min = " & min)
        Console.WriteLine("Max = " & max)
        If prod > 1 Then
            Console.WriteLine("Proizvedenie na polojitelnite = " & prod)
        Else
            Console.WriteLine("Nqma polojitelni elementi za proizvedenie.")
        End If

        '13. Подусловие 2 при четен брой стълбове
        If N Mod 2 = 0 Then
            Dim Avg#
            Avg = AvgMatrix(Y, M, N)
            Console.WriteLine("Sredno aritmetichno Avg = " & Avg)

            Call ChangeMatrix(Y, M, N, Avg)
            Call DisplayMatrix("Promenenata matrica e:", Y, M, N)
        Else
            Console.WriteLine("N e nechetno chislo!")
        End If

        Console.ReadKey()
        Console.BackgroundColor = ConsoleColor.White
        Console.ForegroundColor = ConsoleColor.Black
        Console.Clear()
    End Sub

End Module
