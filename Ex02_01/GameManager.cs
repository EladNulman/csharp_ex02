using System;

namespace Ex02_01
{
	public class GameManager
	{
		private readonly Player r_Player1;
		private readonly Player r_Player2;
		private Board m_Board;
		private Player m_CurrentPlayer;
		private readonly Random r_Random;

		public GameManager()
		{
			r_Random = new Random();
			int boardSize = UI.GetBoardSize();
			Player.eType opponentType = UI.GetGameMode();
			string player1Name = UI.GetPlayerName(1);

			r_Player1 = new Player(player1Name, 'X', Player.eType.Human);

			if(opponentType == Player.eType.Human)
			{
				string player2Name = UI.GetPlayerName(2);
				r_Player2 = new Player(player2Name, 'O', Player.eType.Human);
			}
			else
			{
				r_Player2 = new Player("Computer", 'O', Player.eType.Computer);
			}

			m_Board = new Board(boardSize);
			m_CurrentPlayer = r_Player1;
		}

		public void Run()
		{
			bool keepPlaying = true;

			while(keepPlaying)
			{
				playRound();
				keepPlaying = UI.AskPlayAgain();

				if(keepPlaying)
				{
					m_CurrentPlayer = getOpponent(m_CurrentPlayer);
					m_Board = new Board(m_Board.Size);
				}
			}

			UI.PrintGoodbye();
		}

		private void playRound()
		{
			bool roundOver = false;

			UI.PrintBoard(m_Board);

			while(!roundOver)
			{
				UI.PrintTurn(m_CurrentPlayer);

				bool playerQuit = getMove(out int chosenRow, out int chosenCol);

				if(playerQuit)
				{
					handleQuit();
					roundOver = true;
				}
				else
				{
					m_Board.PlaceSymbol(chosenRow, chosenCol, m_CurrentPlayer.Symbol);
					UI.PrintBoard(m_Board);

					if(m_Board.CheckWin(m_CurrentPlayer.Symbol))
					{
						handleLoss();
						roundOver = true;
					}
					else if(m_Board.IsFull())
					{
						handleDraw();
						roundOver = true;
					}
					else
					{
						switchTurn();
					}
				}
			}

			UI.PrintScore(r_Player1, r_Player2);
		}

		private bool getMove(out int o_Row, out int o_Col)
		{
			bool playerQuit = false;

			o_Row = -1;
			o_Col = -1;

			if(m_CurrentPlayer.Type == Player.eType.Computer)
			{
				getComputerMove(out o_Row, out o_Col);
				UI.PrintComputerMove(o_Row, o_Col);
			}
			else
			{
				playerQuit = UI.GetCellChoice(m_Board, out o_Row, out o_Col);
			}

			return playerQuit;
		}

		private void getComputerMove(out int o_Row, out int o_Col)
		{
			char computerSymbol = m_CurrentPlayer.Symbol;
			bool foundSafeMove = findRandomSafeMove(computerSymbol, out o_Row, out o_Col);

			if(!foundSafeMove)
			{
				pickRandomValidCell(out o_Row, out o_Col);
			}
		}

		private bool findRandomSafeMove(char i_Symbol, out int o_Row, out int o_Col)
		{
			int safeMoveCount = countSafeMoves(i_Symbol);

			o_Row = -1;
			o_Col = -1;

			bool found = safeMoveCount > 0;

			if(found)
			{
				int targetIndex = r_Random.Next(safeMoveCount);
				int currentIndex = 0;

				for(int row = 0; row < m_Board.Size && currentIndex <= targetIndex; row++)
				{
					for(int col = 0; col < m_Board.Size && currentIndex <= targetIndex; col++)
					{
						if(!m_Board.IsCellOccupied(row, col))
						{
							Board testBoard = cloneBoard();
							testBoard.PlaceSymbol(row, col, i_Symbol);

							if(!testBoard.CheckWin(i_Symbol))
							{
								if(currentIndex == targetIndex)
								{
									o_Row = row;
									o_Col = col;
								}

								currentIndex++;
							}
						}
					}
				}
			}

			return found;
		}

		private int countSafeMoves(char i_Symbol)
		{
			int count = 0;

			for(int row = 0; row < m_Board.Size; row++)
			{
				for(int col = 0; col < m_Board.Size; col++)
				{
					if(!m_Board.IsCellOccupied(row, col))
					{
						Board testBoard = cloneBoard();
						testBoard.PlaceSymbol(row, col, i_Symbol);

						if(!testBoard.CheckWin(i_Symbol))
						{
							count++;
						}
					}
				}
			}

			return count;
		}

		private Board cloneBoard()
		{
			Board clone = new Board(m_Board.Size);

			for(int row = 0; row < m_Board.Size; row++)
			{
				for(int col = 0; col < m_Board.Size; col++)
				{
					char cell = m_Board.GetCell(row, col);

					if(cell != Board.k_EmptyCell)
					{
						clone.PlaceSymbol(row, col, cell);
					}
				}
			}

			return clone;
		}

		private void pickRandomValidCell(out int o_Row, out int o_Col)
		{
			o_Row = r_Random.Next(m_Board.Size);
			o_Col = r_Random.Next(m_Board.Size);

			while(m_Board.IsCellOccupied(o_Row, o_Col))
			{
				o_Row = r_Random.Next(m_Board.Size);
				o_Col = r_Random.Next(m_Board.Size);
			}
		}

		private void handleLoss()
		{
			Player winner = getOpponent(m_CurrentPlayer);
			winner.AddPoint();
			UI.PrintWinner(winner);
		}

		private void handleDraw()
		{
			UI.PrintDraw();
		}

		private void handleQuit()
		{
			UI.PrintQuit(m_CurrentPlayer);
			Player winner = getOpponent(m_CurrentPlayer);
			winner.AddPoint();
			UI.PrintWinner(winner);
		}

		private void switchTurn()
		{
			m_CurrentPlayer = getOpponent(m_CurrentPlayer);
		}

		private Player getOpponent(Player i_Player)
		{
			Player opponent;

			if(i_Player == r_Player1)
			{
				opponent = r_Player2;
			}
			else
			{
				opponent = r_Player1;
			}

			return opponent;
		}
	}
}
