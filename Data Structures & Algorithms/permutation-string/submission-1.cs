public class Solution
{
	private bool IsPalindrom(Dictionary<char,int> map,string str)
	{
		foreach(char ch in str)
		{
			if (map.ContainsKey(ch) && map[ch]>0)
			{
				map[ch]--;
			}
			else
			{
				return false;
			}
		}
		return true;
	}
	public bool CheckInclusion(string s1, string s2)
	{
		Dictionary<char,int> map=new Dictionary<char,int>();
		int n1=s1.Length; int n2=s2.Length;
		if (n1 > n2) return false;
		foreach(char c in s1)
		{
			if (map.ContainsKey(c))
			{
				map[c]++;
			}
			else
			{
				map[c] = 1;
			}
		}
		for(int i = 0; i <=n2-n1; i++)
		{
			if (IsPalindrom(new Dictionary<char, int>(map),s2.Substring(i, n1))){
				return true;
			}
		}
		return false;
	}
}