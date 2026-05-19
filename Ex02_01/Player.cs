namespace Ex02_01
{
	public class Player
	{
		public enum eType
		{
			Human,
			Computer
		}

		private readonly string r_Name;
		private readonly char r_Symbol;
		private readonly eType r_Type;
		private int m_Score;

		public Player(string i_Name, char i_Symbol, eType i_Type)
		{
			r_Name = i_Name;
			r_Symbol = i_Symbol;
			r_Type = i_Type;
			m_Score = 0;
		}

		public string Name
		{
			get { return r_Name; }
		}

		public char Symbol
		{
			get { return r_Symbol; }
		}

		public eType Type
		{
			get { return r_Type; }
		}

		public int Score
		{
			get { return m_Score; }
		}

		public void AddPoint()
		{
			m_Score++;
		}
	}
}
