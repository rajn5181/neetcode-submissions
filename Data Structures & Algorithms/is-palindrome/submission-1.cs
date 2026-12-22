
public class Solution
{
	public bool IsPalindrome(string s)
	{
		string cleanString=string.Empty;
		foreach(char c in s)
		{
			if (char.IsLetterOrDigit(c))
			{
				cleanString += (char.ToLower(c));
			}
		}
		Console.WriteLine(cleanString);
		int left = 0, right = cleanString.Length - 1;
		while(left <= right)
		{
			if (cleanString[left] != cleanString[right])
			{
				return false;
			}
			left++;
			right--;
		}
		return true;
	}
}
