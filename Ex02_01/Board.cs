namespace Ex02_01
{
	public class Board
	{
		public const char k_EmptyCell = ' ';
		private readonly int r_Size;
		private readonly char[,] r_Grid;
		private int m_FilledCells;

		public Board(int i_Size)
		{
			r_Size = i_Size;
			r_Grid = new char[i_Size, i_Size];
			m_FilledCells = 0;
			initBoard();
		}

		public int Size
		{
			get { return r_Size; }
		}

		public char GetCell(int i_Row, int i_Col)
		{
			return r_Grid[i_Row, i_Col];
		}

		public bool IsFull()
		{
			return m_FilledCells == r_Size * r_Size;
		}

		public bool IsCellOccupied(int i_Row, int i_Col)
		{
			return r_Grid[i_Row, i_Col] != k_EmptyCell;
		}

		public bool IsRowFull(int i_Row)
		{
			bool rowFull = true;

			for(int col = 0; col < r_Size && rowFull; col++)
			{
				rowFull = r_Grid[i_Row, col] != k_EmptyCell;
			}

			return rowFull;
		}

		public bool IsColumnFull(int i_Col)
		{
			bool colFull = true;

			for(int row = 0; row < r_Size && colFull; row++)
			{
				colFull = r_Grid[row, i_Col] != k_EmptyCell;
			}

			return colFull;
		}

		public void PlaceSymbol(int i_Row, int i_Col, char i_Symbol)
		{
			r_Grid[i_Row, i_Col] = i_Symbol;
			m_FilledCells++;
		}

		public bool CheckWin(char i_Symbol)
		{
			return checkRows(i_Symbol) || checkCols(i_Symbol) || checkDiagonals(i_Symbol);
		}

		private bool checkRows(char i_Symbol)
		{
			bool win = false;

			for(int row = 0; row < r_Size && !win; row++)
			{
				bool fullRow = true;

				for(int col = 0; col < r_Size && fullRow; col++)
				{
					fullRow = r_Grid[row, col] == i_Symbol;
				}

				win = fullRow;
			}

			return win;
		}

		private bool checkCols(char i_Symbol)
		{
			bool win = false;

			for(int col = 0; col < r_Size && !win; col++)
			{
				bool fullCol = true;

				for(int row = 0; row < r_Size && fullCol; row++)
				{
					fullCol = r_Grid[row, col] == i_Symbol;
				}

				win = fullCol;
			}

			return win;
		}

		private bool checkDiagonals(char i_Symbol)
		{
			bool mainDiag = true;
			bool antiDiag = true;

			for(int i = 0; i < r_Size; i++)
			{
				if(r_Grid[i, i] != i_Symbol)
				{
					mainDiag = false;
				}

				if(r_Grid[i, r_Size - 1 - i] != i_Symbol)
				{
					antiDiag = false;
				}
			}

			return mainDiag || antiDiag;
		}

		private void initBoard()
		{
			for(int row = 0; row < r_Size; row++)
			{
				for(int col = 0; col < r_Size; col++)
				{
					r_Grid[row, col] = k_EmptyCell;
				}
			}
		}
	}
}
