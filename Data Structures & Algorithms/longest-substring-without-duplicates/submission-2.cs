public class Solution
{
	public int LengthOfLongestSubstring(string s)
	{
		if (s == "") return 0;
		Dictionary<char,int> map=new Dictionary<char,int>();
		int right = 0;
		int maxLen = 1;
		for(int i=0;  i<s.Length; i++)
		{
			if (map.ContainsKey(s[i]))
			{
				map[s[i]]++;			

			}
			else
			{
				map.Add(s[i], 1);
			}
			while (map[s[i]] > 1 && right < i)
			{
				map[s[right]]--;
				right++;
			}
			maxLen = Math.Max(maxLen, i - right + 1);
		}
		return maxLen;
	}
}