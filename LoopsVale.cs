 //Count Down from 10 to 1 
        for (int i = 10; i >= 1; i--)
        {
            Console.WriteLine(i);
        }

        Console.WriteLine();

//Print Odd Numbers 1 to 50
        int j = 1;
        while (j <= 50)
        {
            Console.Write(j + " ");
            j += 2;
        }
        Console.WriteLine("\n");

//Power of a Number
        
        int baseNum = 2, exp = 5;
        int result = 1, k = 0;

        do
        {
            result *= baseNum;
            k++;
        } while (k < exp);

        Console.WriteLine("Result: " + result);
        Console.WriteLine();

// Sum of Squares of first 10 numbers
        
        int sumSq = 0;
        for (int m = 1; m <= 10; m++)
        {
            sumSq += m * m;
        }
        Console.WriteLine("Sum of Squares = " + sumSq);
        Console.WriteLine();

    
// Sum of Odd Digits

        int num = 123456789;
        int sumOdd = 0;

        while (num > 0)
        {
            int digit = num % 10;
            if (digit % 2 == 1)
            {
                sumOdd += digit;
            }
            num /= 10;
        }
        Console.WriteLine("Sum of Odd Digits = " + sumOdd);

