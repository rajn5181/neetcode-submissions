using System.Collections.Generic;

public class Solution
{
	public List<List<string>> GroupAnagrams(string[] strs)
	{
		Dictionary<string, List<string>> map = new Dictionary<string, List<string>>();
		List<string> res = new List<string>();
		for(int i = 0; i < strs.Length; i++)
		{
			string str =String.Concat(strs[i].Order());
			if (!map.ContainsKey(str))
			{
				map[str] = new List<string>();
			}
			map[str].Add(strs[i]);
		}
		return new List<List<string>>(map.Values);
		
		
	}
}
