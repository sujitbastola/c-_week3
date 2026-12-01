namespace OperatorsAndControlFlow
{
    class Program
    {
        static void Main()
        {
            // Add Task 1 to Task 6 here, in this order.
            // ---- Task 1 ----
            int points = 10;                 // TODO 1: start with 10 points
            points += 5;                     // TODO 2: add 5 using +=, then double using *=
            points *= 2;                     // TODO 3: compare final points with 25 using >= and print the bool
            Console.WriteLine("final points: " + points); // TODO 3: compare final points with 25 using >= and print the bool
            Console.WriteLine("At least 25 points:" + (points >= 25)); // TODO 4: use points++ and ++points in two separate expressions
            Console.WriteLine("points++ returned 30;" + (points++)); // TODO 4: use points++ and ++points in two separate expressions
                                                                     // TODO 4: use points++ and ++points in two separate expressions
            Console.WriteLine("++points returned 32;" + (++points));                          // TODO 4: use points++ and ++points in two separate expressions


            // ---- Task 2 ----
            int marks = 72;                  // TODO 1: change these two values to test
            int attendance = 80;

            // TODO 2: grade A for 80+, B for 65–79, C for 50–64, otherwise Fail
            string grade = "";
            if (marks >= 80)
            {
                grade = "A";
            }
            else if (marks >= 65)
            {
                grade = "B";
            }
            else if (marks >= 50)
            {
                grade = "C";
            }
            else
            {
                grade = "Fail";
            }
            // TODO 3: eligible when marks >= 50 AND attendance >= 75
            bool isEligible = marks >= 50 && attendance >= 75;


            Console.WriteLine($"Marks: {marks}, Attendance: {attendance}");
            Console.WriteLine($"Grade: {grade}");
            Console.WriteLine($"Pass eligible: {isEligible}");



            // ---- Task 3 ----
            int choice = 2;

            Console.WriteLine("Library Menu");
            Console.WriteLine("1. Borrow   2. Return   3. Renew");
            Console.WriteLine($"Selected choice: {choice}");

            // Switch statement
            switch (choice)
            {
                case 1:
                    Console.WriteLine("You selected Borrow Book.");
                    break;

                case 2:
                    Console.WriteLine("You selected Return Book.");
                    break;

                case 3:
                    Console.WriteLine("You selected Renew Book.");
                    break;

                default:
                    Console.WriteLine("Invalid choice. Please select 1, 2 or 3.");
                    break;
            }

            // Null-coalescing operator (??)
            string? userName = null;

            Console.WriteLine($"Welcome, {userName ?? "Guest"}");

            // Null-coalescing assignment operator (??=)
            userName ??= "Guest";

            Console.WriteLine($"Username: {userName}");

            // ---- Task 4 ----
            int[] dailyAttendance = { 20, 22, 21, 24, 23 }; // TODO 1: Monday to Friday
            int total = 0;

            // TODO 2: foreach — print each value and add it to total
            foreach (int attendanceCount in dailyAttendance)
            {
                Console.WriteLine($"Attendance: {attendanceCount}");
                total += attendanceCount;
            }
            // TODO 3: for — print "Day 1: 20" through "Day 5: 23"
            for (int i = 0; i < dailyAttendance.Length; i++)
            {
                Console.WriteLine($"Day {i + 1}: {dailyAttendance[i]}");
            }
            // TODO 4: while — count down from 3 to 1
            int count = 3;
            while (count > 0)
            {
                Console.WriteLine($"Countdown: {count}");
                count--;
            }
            // TODO 5: do-while — print "Attendance recorded" once with runAgain = false
            bool runAgain = false;
            do
            {
                Console.WriteLine("Attendance recorded");
            } while (runAgain);

            // ---- Task 5 ----
            // TODO 1: nested for loops printing "Row 1 - Seat 1" to "Row 3 - Seat 4"
            for (int row = 1; row <= 3; row++)
            {
                for (int seat = 1; seat <= 4; seat++)
                {
                    Console.WriteLine($"Row {row} - Seat {seat}");
                }
            }
            // TODO 1: count and print the total number of seats
            int totalSeats = 0;
            for (int row = 1; row <= 3; row++)
            {
                for (int seat = 1; seat <= 4; seat++)
                {
                    totalSeats++;
                }
            }
            Console.WriteLine($"Total seats: {totalSeats}");
            // TODO 2: for 1 to 10, continue at 5 and break at 8
            for (int i = 1; i <= 10; i++)
            {
                if (i == 5)
                {
                    continue;
                }
                if (i == 8)
                {
                    break;
                }
                Console.Write($"{i} ");
            }
            Console.WriteLine();

            // ---- Task 6 ----
            // TODO 1: ask for two integers with Console.ReadLine()
            Console.Write("Enter the first integer: ");
            string input1 = Console.ReadLine();
            Console.Write("Enter the second integer: ");
            string input2 = Console.ReadLine();

            // TODO 2: inside try, int.Parse both inputs and divide first by second
            try
            {
                int num1 = int.Parse(input1);
                int num2 = int.Parse(input2);
                int result = num1 / num2;
                Console.WriteLine($"Result: {result}");
            }
            // TODO 3: catch FormatException and DivideByZeroException separately
            catch (FormatException)
            {
                Console.WriteLine("Please enter valid integers.");
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("The second integer cannot be zero.");
            }
            // TODO 4: finally prints "Calculation complete"
            finally
            {
                Console.WriteLine("Calculation complete");
            }


        }
    }
}
