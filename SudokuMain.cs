using System.Diagnostics;

///Stores the possibilities as objects. More efficient than having a 2D array for each possibility lol
///Just learned what Structs were here. A class with attributes only, no methods. 
struct IndvCell
{
    public int value;
    public List<int> possiblePossibilities;
    public int houseNum;
    public IndvCell()
    {
        value = 0;
        possiblePossibilities = [1, 2, 3, 4, 5, 6, 7, 8, 9];
        houseNum = 0;
    }
}

class MainSudoku
{
    public static void Main(string[] args)
    {
        string filePath = " ";
        bool QUIT = false;

        ///This should be a correct board format. 
        ///[0][0] -> [2][2] is the first square
        ///[0][3] -> [2][5] is the second square
        ///[0][6] -> [2][8] is the third square

        ///Calling constructor on each cell to make it not be null and assigning it it's house. 
        IndvCell[,] sudokuBoard2 = new IndvCell[9, 9];

        for (int r = 0; r < 9; r++)
        {
            for (int c = 0; c < 9; c++)
            {
                sudokuBoard2[r, c] = new IndvCell();
                sudokuBoard2[r, c].houseNum = 3 * (int)(r / 3) + (int)(c / 3);
            }
        }
        while (!QUIT)
        {
            Console.WriteLine("\n[Welcome to my Sudoku Solver!]\n");
            Console.WriteLine("Please select your desired option below.");
            Console.WriteLine();
            Console.WriteLine("1.) Set file path for CSV files.");
            Console.WriteLine("2.) Print unsolved imported Sudoku Board.");
            Console.WriteLine("3.) Solve imported Sudoku Board.");
            Console.WriteLine("4.) End program");
            Console.WriteLine();
            Console.Write("Selection -> ");
            int selection = Convert.ToInt32(Console.ReadLine());
            switch (selection)
            {
                case 1:
                    bool yesNo = false;

                    Console.WriteLine("Be sure to add a '\\' for every '\'!");
                    Console.WriteLine("An example is: 'C:\\\\Users\\\\Shado\\\\source\\\\repos\\\\Sudoku Solver\\\\Sudoku Solver\\\\Sudoku.csv\'");
                    while (!yesNo)
                    {
                        Console.WriteLine("Please enter your file path: ");
                        Console.WriteLine();
                        filePath = Console.ReadLine();
                        Console.WriteLine();
                        Console.WriteLine("Is " + filePath + " the correct file path? (yes or no)");
                        string answer = Console.ReadLine().ToLower();
                        if (answer == "yes")
                            Console.WriteLine("\nGreat!\n");
                        break;
                    }
                    break;
                case 2:
                    Stopwatch clock = new Stopwatch();
                    clock.Start();

                    Console.WriteLine("Here is the unsolved Sudoku Board you imported!");
                    Console.WriteLine("Printing Board...");
                    PrintBoard(FillBoard(sudokuBoard2, filePath));

                    clock.Stop();

                    TimeSpan elapsedTime = clock.Elapsed;
                    Console.Write("[Seconds.Milliseconds.Microseconds.Nanoseconds]");
                    string formattedTime = String.Format("{0:00}.{1:00}.{2:00}.{3:00}",
                    elapsedTime.Seconds, elapsedTime.Milliseconds, elapsedTime.Microseconds, elapsedTime.Nanoseconds);

                    Console.WriteLine("\nThis operation took me: " + formattedTime);
                    break;
                case 3:
                    Stopwatch clock2 = new Stopwatch();
                    clock2.Start();

                    Console.WriteLine("Here is the solved Sudoku Board you imported!");
                    Console.WriteLine("Printing Board... \n\n\n\n\n\t  Sudoku Game");
                    SolveBoard(FillBoard(sudokuBoard2, filePath));
                    Console.WriteLine("\n\n\n\n\t  Solved");
                    PrintBoard(sudokuBoard2);

                    clock2.Stop();

                    TimeSpan elapsedTime2 = clock2.Elapsed;
                    Console.Write("[Seconds.Milliseconds.Microseconds.Nanoseconds]");
                    string formattedTime2 = String.Format("{0:00}.{1:00}.{2:00}.{3:00}",
                    elapsedTime2.Seconds, elapsedTime2.Milliseconds, elapsedTime2.Microseconds, elapsedTime2.Nanoseconds);
                    Console.WriteLine("\nThis operation took me: " + formattedTime2);
                    break;
                case 4:
                    Console.WriteLine("Hope you enjoyed!");
                    Console.WriteLine("Ending program....");
                    QUIT = true;
                    break;
            }
            if (!QUIT)
            {
                Console.WriteLine("\nReturning to menu...");
            }

        }
    }

    ///Simple print method for the board
    public static void PrintBoard(IndvCell[,] boardToPrint)
    {
        Console.WriteLine("\n\n");

        ///row
        for (int i = 0; i < 9; i++)
        {
            if (i % 3 == 0)
            {
                Console.WriteLine();
            }
            ///column
            for (int j = 0; j < 9; j++)
            {
                if (j % 3 == 0)
                {
                    Console.Write(" ");
                }
                Console.Write("[" + boardToPrint[i, j].value + "]");
            }
            Console.WriteLine();
        }
        Console.WriteLine();
        
    }

    /// Figure out how to parse a 1D string array of CSV data to a 2D int array
    public static IndvCell[,] FillBoard(IndvCell[,] boardToFill, string sudokuFilePath)
    {
        string[] sudokuDataLines = File.ReadAllLines(sudokuFilePath);

        ///just in case it reads nothing 
        if (sudokuDataLines.Length == 0)
        {
            return boardToFill;
        }

        int rowsNum = sudokuDataLines.Length;
        int colsNum = sudokuDataLines[0].Split(',').Length;

        for (int r = 0; r < rowsNum; r++)
        {
            string[] values = sudokuDataLines[r].Split(',');
            for (int c = 0; c < colsNum; c++)
            {
                ///Googled a solution here to parse the values
                if (int.TryParse(values[c], out int parsedValue))
                {
                    boardToFill[r, c].value = parsedValue;
                }
                else
                {
                    Console.WriteLine($"Warning: Could not parse '{values[c]}' to int at row {r}, column {c}.");
                }
            }
        }
        return boardToFill;
    }

    ///Iterating through the 2D array and applying numbers 1-9
    public static IndvCell[,] SolveBoard(IndvCell[,] boardToSolve)
    {
        ///-------------------------------------------CHECK VALIDITY-------------------------------------------------------///
        int turnNum = 0;
        ///row
        for (int r = 0; r < 9; r++)
        {
            ///col
            for (int c = 0; c < 9; c++)
            {
                ///Checking if the value isn't zero, if it is not zero, i skip the whole process and move on. 
                ///0 means we have not evaluated yet. 
                if (boardToSolve[r, c].value != 0)
                    continue;

                ///Number to Check 1-9 (set in the IndvCell Struct)
                ///Checking validity of possibilities (3rd Dimension list for each cell)
                ///Copying list to safely remove and avoid concurrent modification issue. (Removing while list size decreases and incrementer increases)
                foreach (int num in boardToSolve[r, c].possiblePossibilities.ToList())
                {
                    ///Does not remove from the possible list of possibilities for the correct number
                    /*if (IsValidNum(BoardToSolve, c, num) && IsValidNum(BoardToSolve, r, num))
                        continue;*/

                    if (IsValidNum(boardToSolve, r, c, boardToSolve[r, c].houseNum, num))
                        continue;

                    ///Removes if it deems the possibility not valid
                    boardToSolve[r, c].possiblePossibilities.Remove(num);

                    ///makes sure the number num is valid, if not then continue (skip loop iteration)
                    ///This phase of my Ai would work on placing a valid number, but it would soft-lock my board due to it not evaluating possibilities and just placing.
                }
            }
        }
        ///-------------------------------------------SET VALUES-------------------------------------------------------///
        bool progress = true;

        /// Here I repeat elimination and assignment as long as we make progress. An issue before was that I would only go through one round
        /// of elimination. I loop it again to correct that. 
        while (progress)
        {
            progress = false;

            /// --- Elimination phase ---
            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    if (boardToSolve[r, c].value != 0)
                        continue;

                    foreach (int num in boardToSolve[r, c].possiblePossibilities.ToList())
                    {
                        if (IsValidNum(boardToSolve, r, c, boardToSolve[r, c].houseNum, num))
                            continue;

                        boardToSolve[r, c].possiblePossibilities.Remove(num);
                    }
                }
            }

            /// --- Assignment phase ---
            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    if (boardToSolve[r, c].value != 0)
                        continue;

                    // assign if only one possibility left
                    if (boardToSolve[r, c].possiblePossibilities.Count == 1)
                    {
                        boardToSolve[r, c].value = boardToSolve[r, c].possiblePossibilities[0];
                        turnNum++;
                        progress = true;

                        PrintBoard(boardToSolve);
                        Console.WriteLine();
                        Console.WriteLine("This is turn " + turnNum);
                        Console.WriteLine("Made a move at (" + (r + 1) + ", " + (c + 1) + ") and added [" + boardToSolve[r, c].possiblePossibilities[0] + "]");
                        Console.WriteLine("It's house is " + (boardToSolve[r, c].houseNum));
                    }
                }
            }
        }
        return boardToSolve;
    }

    ///IsValidNum checks to make sure the row and column methods are correct. 
    public static bool IsValidNum(IndvCell[,] boardToCheck, int row, int col, int houseNum, int numToFind)
    {
        ///Should return true when the number was not found in both the row and column and house
        if (!CheckRow(boardToCheck, row, numToFind) && !CheckCol(boardToCheck, col, numToFind) && !CheckHouse(boardToCheck, houseNum, numToFind))
            return true;

        return false;
    }

    public static bool CheckRow(IndvCell[,] boardToCheck, int rowNumIndex, int numToFind)
    {
        ///If I find the number that I'm trying to place, return true. True as in I found the number, therefor that number won't work.
        ///A little backwards of a boolean but it makes sense either way. 
        for (int c = 0; c < 9; c++)
        {
            if (numToFind == boardToCheck[rowNumIndex, c].value)
                return true;
        }

        return false;
    }

    public static bool CheckCol(IndvCell[,] boardToCheck, int colNumIndex, int numToFind)
    {
        ///If I find the number that I'm trying to place, return true. True as in I found the number, therefor that number won't work.
        ///A little backwards of a boolean but it makes sense either way. 
        for (int r = 0; r < 9; r++)
        {
            if (numToFind == boardToCheck[r, colNumIndex].value)
                return true;
        }

        return false;
    }

    public static bool CheckHouse(IndvCell[,] boardToCheck, int houseNum, int numToFind)
    {
        for (int r = 0; r < 9; r++)
        {
            for (int c = 0; c < 9; c++)
            {
                if (boardToCheck[r, c].houseNum == houseNum && boardToCheck[r, c].value == numToFind)
                    return true; ///The number is found within the box (this 3x3 grid)
            }
        }
        return false;
    }
}



