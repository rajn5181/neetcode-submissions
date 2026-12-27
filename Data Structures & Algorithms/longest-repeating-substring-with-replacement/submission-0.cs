public class Solution
{
	public int CharacterReplacement(string s, int k)
	{
		Dictionary<char,int> map= new Dictionary<char, int> ();
		int n = s.Length;
		int right = 0;
		int maxWinsize = 0;
		int maxfq = 0;
		for(int i=0; i<n; i++)
		{
			
			if (map.ContainsKey(s[i]))
			{
				map[s[i]]++;
			}
			else
			{
				map.Add(s[i], 1);
			}
			maxfq = Math.Max(maxfq, map[s[i]]);
			while (Math.Abs(i-right+1)-maxfq>k)
			{
				map[s[right]]--;
				right++;
			}
			maxWinsize = Math.Max(i-right+1, maxWinsize);

		}
		return maxWinsize;
	}
}