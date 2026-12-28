public class Solution
{
	public int MySqrt(int x)
	{
		int left = 1, right = x;
		while (left <= right)
		{
			int mid = left + (right - left) / 2;
			long val = (long)mid * mid;
			if (val == x)
			{
				return mid;
			}
			else if (val < x)
			{
				left = mid + 1;
			}
			else
			{
				right = mid - 1;
			}

		}
		return right;
	}
}
//public class Program
//{
//	public static void Main(string[] args)
//	{
//		Solution solution = new Solution();
//		int x = 13;
//		solution.MySqrt(x);
//	}
//}