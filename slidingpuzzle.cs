// using System;
// using System.Runtime.InteropServices;

// namespace HelloWorld
// {
//     class Program
//     {

//         public int[][] data = [
//             [1, 2, 3],
//             [4, 5, 6],
//             [7, 8, 0]
//         ];

//         // this is what the thing is gonna be based on the functions
//         // [1, 2, 3]
//         // [4, 5, 6]
//         // [7, 8, 9]

//         public void printData()
//         {
//             for (int i = 0; i < 3; i++)
//             {
//                 for (int j = 0; j < 3; j++)
//                 {
//                     Console.Write(data[i][j]);
//                     Console.Write(" ");
//                 }

//                 Console.WriteLine();
//             }

//             Console.WriteLine();
//         }

//         int emptySpot = -1; // all code is gonna be written based on this thing ^^^

//         static void Main(string[] args)
//         {
//             Console.WriteLine("Hello, World!");
//         }

//         /// <summary>
//         /// 
//         /// </summary>
//         /// <param name="spot"></param>
//         /// <returns></returns>
//         int GetValueFromSpot(int spot)
//         {
//             int col = (spot - 1) % 3;
//             int row = (spot - 1) / 3;
//             return data[row][col];
//         }

//         /// <summary>
//         /// Set a value at a spot in the data
//         /// </summary>
//         /// <param name="spot">The spot you want to set</param>
//         /// <param name="value">The value you want to put at the spot</param>
//         void SetValueAtSpot(int spot, int value)
//         {
//             int col = (spot - 1) % 3;
//             int row = (spot - 1) / 3;
//             data[row][col] = value;
//         }

//         /// <summary>
//         /// uses data, and returns an int from 1-9 to see which spot is the empty one (0)
//         /// </summary>
//         /// <returns></returns>
//         int FindEmptySpot() // spot 1-9
//         {
//             for (int i = 0; i < 3; i++)
//             {
//                 for (int j = 0; j < 3; j++)
//                 {
//                     if (data[i][j] == 0)
//                     {
//                         return (i * 3) + 1 + j;
//                     }
//                 }
//             }
//             // if something goes really wrong
//             return -1;
//         }

//         /// <summary>
//         /// using the given empty spot, returns an aray of valid spots that it can swap with
//         /// </summary>
//         /// <param name="emptySpot">empty spot of the data</param>
//         /// <returns>returns a size 4 array in the order of [top, left, bottom, right] of the valid spot, -1 denotes that the spot is invalid</returns>
//         int[] FindValidMoves(int emptySpot)
//         {
//             int[] validSpots = [-1, -1, -1, -1];
//             int col = (emptySpot - 1) % 3;
//             int row = (emptySpot - 1) / 3;

//             // top num
//             if (row - 1 >= 0) {validSpots[0] = ((row - 1) * 3) + col + 1;} // top num
//             if (col - 1 >= 0) {validSpots[1] = (row * 3) + col;} // left num
//             if (col + 1 >= 2) {validSpots[2] = ((row + 1) * 3) + col - 1;} // bottom num
//             if (row + 1 >= 2) {validSpots[3] = (row * 3) + col + 2;} // right num

//             return validSpots;

//         }

//         /// <summary>
//         /// given a spot on the board, returns if it is a valid move
//         /// </summary>
//         /// <param name="spot">a given spot on the board</param>
//         /// <returns>a boolean value representing if the move is valid</returns>
//         bool CheckValidMove(int spot)
//         {
//             emptySpot = FindEmptySpot();
//             int[] validMoves = FindValidMoves(emptySpot);

//             for (int i = 0; i < 4; i++)
//             {
//                 if (validMoves[i] == spot) {return true;}
//             }

//             return false;
//         }

//         /// <summary>
//         /// given a spot, check if it's valid and then swap the empty spot and the spot
//         /// </summary>
//         /// <param name="spot">given spot</param>
//         void DoMove(int spot)
//         {
//             if (CheckValidMove(spot)) // if the spot is a valid move
//             {
//                 int temp = GetValueFromSpot(spot); // save the value of the spot you're clicking on
//                 int newNotEmptySpot = emptySpot; // save the spot of the empty spot
//                 SetValueAtSpot(newNotEmptySpot, temp);
//                 SetValueAtSpot(spot, 0);   
//             }
//         }

//         public void press1()
//         {
            
//         }
//         public void press2() {}
//         public void press3() {}
//         public void press4() {}
//         public void press5() {}
//         public void press6() {}
//         public void press7() {}
//         public void press8() {}
//         public void press9() {}

//     }
// }


using System;
					
public class Program
{
	
	public int[][] data = [
            [1, 2, 3],
            [4, 5, 6],
            [7, 8, 0]
        ];

    public void SetPuzzle()
    {
        data = [
            [3, 4, 5],
            [7, 2, 8],
            [1, 6, 0]
        ];
    }

	// this is what the thing is gonna be based on the functions
	// [1, 2, 3]
	// [4, 5, 6]
	// [7, 8, 9]
	
	public void printData()
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Console.Write(data[i][j]);
					Console.Write(" ");
                }

                Console.WriteLine();
            }
			Console.WriteLine();
        }

	int emptySpot = -1; // all code is gonna be written based on this thing ^^^


	int GetValueFromSpot(int spot)
	{
		int col = (spot - 1) % 3;
		int row = (spot - 1) / 3;
		return data[row][col];
	}

	/// <summary>
	/// Set a value at a spot in the data
	/// </summary>
	/// <param name="spot">The spot you want to set</param>
	/// <param name="value">The value you want to put at the spot</param>
	void SetValueAtSpot(int spot, int value)
	{
		int col = (spot - 1) % 3;
		int row = (spot - 1) / 3;
		data[row][col] = value;
	}

	/// <summary>
	/// uses data, and returns an int from 1-9 to see which spot is the empty one (0)
	/// </summary>
	/// <returns></returns>
	int FindEmptySpot() // spot 1-9
	{
		for (int i = 0; i < 3; i++)
		{
			for (int j = 0; j < 3; j++)
			{
				if (data[i][j] == 0)
				{
					return (i * 3) + 1 + j;
				}
			}
		}
		// if something goes really wrong
		return -1;
	}

	/// <summary>
	/// using the given empty spot, returns an aray of valid spots that it can swap with
	/// </summary>
	/// <param name="emptySpot">empty spot of the data</param>
	/// <returns>returns a size 4 array in the order of [top, left, bottom, right] of the valid spot, -1 denotes that the spot is invalid</returns>
	int[] FindValidMoves(int emptySpot)
	{
		int[] validSpots = [-1, -1, -1, -1];
		int col = (emptySpot - 1) % 3;
		int row = (emptySpot - 1) / 3;

		// top num
		if (row - 1 >= 0) {validSpots[0] = ((row - 1) * 3) + col + 1;} // top num
		if (col - 1 >= 0) {validSpots[1] = (row * 3) + col;} // left num
		if (row + 1 <= 2) {validSpots[2] = ((row + 1) * 3) + col - 1;} // bottom num
		if (col + 1 <= 2) {validSpots[3] = (row * 3) + col + 2;} // right num

		return validSpots;

	}

	/// <summary>
	/// given a spot on the board, returns if it is a valid move
	/// </summary>
	/// <param name="spot">a given spot on the board</param>
	/// <returns>a boolean value representing if the move is valid</returns>
	bool CheckValidMove(int spot)
	{
		emptySpot = FindEmptySpot();
		int[] validMoves = FindValidMoves(emptySpot);

		for (int i = 0; i < 4; i++)
		{
			if (validMoves[i] == spot) {return true;}
		}

		return false;
	}

	/// <summary>
	/// given a spot, check if it's valid and then swap the empty spot and the spot
	/// </summary>
	/// <param name="spot">given spot</param>
	void DoMove(int spot)
	{
		if (CheckValidMove(spot)) // if the spot is a valid move
		{
			int temp = GetValueFromSpot(spot); // save the value of the spot you're clicking on
			int newNotEmptySpot = emptySpot; // save the spot of the empty spot
			SetValueAtSpot(newNotEmptySpot, temp);
			SetValueAtSpot(spot, 0);   
		}
	}

	public void press1()
    {
        DoMove(1);
    }
	public void press2()
    {
        DoMove(2);
    }
	public void press3()
    {
        DoMove(3);
    }
	public void press4()
    {
        DoMove(4);
    }
	public void press5()
    {
        DoMove(5);
    }
	public void press6()
    {
        DoMove(6);
    }
	public void press7()
    {
        DoMove(7);
    }
	public void press8()
    {
        DoMove(8);
    }
	public void press9()
    {
        DoMove(9);
    }
	
	public static void Main() {
		Program thing = new Program();
        thing.SetPuzzle();
		thing.emptySpot = thing.FindEmptySpot();
		thing.printData();
		// thing.DoMove(6);
		// thing.printData();
		// thing.DoMove(5);
		// thing.printData();
        // thing.DoMove(2);
        // thing.printData();
	}
	
}