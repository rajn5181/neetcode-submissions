public class Solution
{
	public string helper(string s1, string s2)
	{
		string curr_pref = "";
		for(int i=0; i<Math.Min(s1.Length, s2.Length); i++)
		{
			if (s1[i]==s2[i])
			{
				curr_pref += s2[i];
			}
			else
			{
				break;
			}
		}
		return curr_pref;
	}
	public string LongestCommonPrefix(string[] strs)
	{
		string curr_prefix = strs[0];
		for(int i=1; i<strs.Length; i++)
		{
			curr_prefix= helper(curr_prefix,strs[i]);
		}
		return curr_prefix;
	}
}