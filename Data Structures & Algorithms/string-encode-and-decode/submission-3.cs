public class Solution
{

	public string Encode(IList<string> strs)
	{
		string encodestring = string.Empty;
		foreach (var item in strs)
		{

			encodestring += item.Length + "#" + item;
			
		}
		return encodestring;
	}

	public List<string> Decode(string s)
	{
		List<string> res= new List<string>();
		int i = 0;
		while (i < s.Length)
		{
			int j = i;
			while(s[j] != '#')
			{
				j++;
			}
			int lenghth = int.Parse(s.Substring(i, j - i));
			string word= s.Substring(j+1,lenghth);
			res.Add(word);
			i = j + 1 + lenghth;
		}
		return res;
		
	}
}
