using System;
using Ex02.ConsoleUtils;

namespace Ex02_01
{
	public static class UI
	{
		public static int GetBoardSize()
		{
			int size = 0;
			bool validInput = false;

			Console.WriteLine("Welcome to Reverse Tic-Tac-Toe!");
			Console.WriteLine("================================");

			while(!validInput)
			{
				Console.Write("Enter board size (3-9): ");
				string input = Console.ReadLine();

				validInput = int.TryParse(input, out size) && size >= 3 && size <= 9;

				if(!validInput)
				{
					Console.WriteLine("Invalid input. Please enter a number between 3 and 9.");
				}
			}

			return size;
		}

		public static Player.eType GetGameMode()
		{
			Player.eType opponentType = Player.eType.Human;
			bool validInput = false;

			while(!validInput)
			{
				Console.WriteLine("Choose game mode:");
				Console.WriteLine("  1. Player vs Player");
				Console.WriteLine("  2. Player vs Computer");
				Console.Write("Your choice: ");

				string input = Console.ReadLine();

				if(input == "1")
				{
					opponentType = Player.eType.Human;
					validInput = true;
				}
				else if(input == "2")
				{
					opponentType = Player.eType.Computer;
					validInput = true;
				}
				else
				{
					Console.WriteLine("Invalid choice. Please enter 1 or 2.");
				}
			}

			return opponentType;
		}

		public static string GetPlayerName(int i_PlayerNumber)
		{
			string name = string.Empty;

			while(name == string.Empty)
			{
				Console.Write(string.Format("Enter name for Player {0}: ", i_PlayerNumber));
				name = Console.ReadLine().Trim();

				if(name == string.Empty)
				{
					Console.WriteLine("Name cannot be empty.");
				}
			}

			return name;
		}

		public static bool GetCellChoice(Board i_Board, out int o_Row, out int o_Col)
		{
			bool quit = false;

			o_Row = -1;
			o_Col = -1;

			int boardSize = i_Board.Size;
			bool validInput = false;

			while(!validInput)
			{
				Console.Write(string.Format("Enter row (1-{0}) or Q to quit: ", boardSize));
				string rowInput = Console.ReadLine().Trim();

				if(rowInput.ToUpper() == "Q")
				{
					quit = true;
					validInput = true;
				}
				else if(int.TryParse(rowInput, out o_Row) && o_Row >= 1 && o_Row <= boardSize)
				{
					if(i_Board.IsRowFull(o_Row - 1))
					{
						Console.WriteLine("That row is full! Please choose a different row.");
					}
					else
					{
						bool colValid = false;

						while(!colValid)
						{
							Console.Write(string.Format("Enter column (1-{0}) or Q to quit: ", boardSize));
							string colInput = Console.ReadLine().Trim();

							if(colInput.ToUpper() == "Q")
							{
								quit = true;
								colValid = true;
								validInput = true;
							}
							else if(int.TryParse(colInput, out o_Col) && o_Col >= 1 && o_Col <= boardSize)
							{
								if(i_Board.IsColumnFull(o_Col - 1))
								{
									Console.WriteLine("That column is full! Please choose a different column.");
								}
								else if(i_Board.IsCellOccupied(o_Row - 1, o_Col - 1))
								{
									Console.WriteLine("That cell is already taken! Please choose a different row.");
									colValid = true;
								}
								else
								{
									o_Row--;
									o_Col--;
									colValid = true;
									validInput = true;
								}
							}
							else
							{
								Console.WriteLine(string.Format("Invalid column. Please enter a number between 1 and {0}.", boardSize));
							}
						}
					}
				}
				else
				{
					Console.WriteLine(string.Format("Invalid row. Please enter a number between 1 and {0}.", boardSize));
				}
			}

			return quit;
		}

		public static void PrintBoard(Board i_Board)
		{
			Screen.Clear();
			int size = i_Board.Size;
			string separator = new string('=', size * 4 + 1);

			Console.Write("  ");
			for(int col = 0; col < size; col++)
			{
				Console.Write(string.Format("  {0} ", col + 1));
			}

			Console.WriteLine();

			for(int row = 0; row < size; row++)
			{
				Console.Write(string.Format("{0}|", row + 1));

				for(int col = 0; col < size; col++)
				{
					Console.Write(string.Format(" {0} |", i_Board.GetCell(row, col)));
				}

				Console.WriteLine();
				Console.WriteLine(string.Format("  {0}", separator));
			}

			Console.WriteLine();
		}

		public static void PrintTurn(Player i_Player)
		{
			Console.WriteLine(string.Format("{0}'s turn ({1}):", i_Player.Name, i_Player.Symbol));
		}

		public static void PrintWinner(Player i_Winner)
		{
			Console.WriteLine(string.Format("{0} wins this round!", i_Winner.Name));
		}

		public static void PrintDraw()
		{
			Console.WriteLine("It's a draw!");
		}

		public static void PrintQuit(Player i_Quitter)
		{
			Console.WriteLine(string.Format("{0} quit the game.", i_Quitter.Name));
		}

		public static void PrintScore(Player i_Player1, Player i_Player2)
		{
			Console.WriteLine("--- Score ---");
			Console.WriteLine(string.Format("{0}: {1}", i_Player1.Name, i_Player1.Score));
			Console.WriteLine(string.Format("{0}: {1}", i_Player2.Name, i_Player2.Score));
			Console.WriteLine("-------------");
		}

		public static bool AskPlayAgain()
		{
			bool playAgain = false;
			bool validInput = false;

			while(!validInput)
			{
				Console.Write("Play again? (Y/N): ");
				string input = Console.ReadLine().Trim().ToUpper();

				if(input == "Y" || input == "N")
				{
					playAgain = input == "Y";
					validInput = true;
				}
				else
				{
					Console.WriteLine("Please enter Y or N.");
				}
			}

			return playAgain;
		}

		public static void PrintComputerMove(int i_Row, int i_Col)
		{
			Console.WriteLine(string.Format("Computer chose row {0}, column {1}.", i_Row + 1, i_Col + 1));
		}

		public static void PrintGoodbye()
		{
			Console.WriteLine("Thanks for playing! Goodbye.");
		}
	}
}
