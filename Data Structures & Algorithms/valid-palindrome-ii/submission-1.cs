using System.Runtime.Intrinsics.X86;

public class Solution
{
	public bool IsPalindrom(string s,int left, int right)
	{
		while (left < right)
		{
			if (s[left] != s[right])
			{
				return false;
			}
			left++;
			right--;
		}
		return true;
	}
	public bool ValidPalindrome(string s)
	{
		int left = 0;
		int right = s.Length - 1;
		while(left < right)
		{
			if(s[left] != s[right])
			{
				return IsPalindrom(s, left + 1, right) || IsPalindrom(s, left, right - 1);
			}
			left++; right--;
		}
		return true;


	}
}