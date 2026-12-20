public class Solution
{
	public int LongestConsecutive(int[] nums)
	{
		if (nums.Length == 0) return 0;
		int res = 0;
		int maxres = 0;
		HashSet<int> lookup= new HashSet<int>(nums);
		foreach(int num in nums)
		{
			if (!lookup.Contains(num-1))
			{
				res = 1;
				int n = num;
				while (lookup.Contains(n + 1))
				{
					res++;
					n++;
				}
				maxres = Math.Max(maxres, res);
			}

		}
		
		//maxres=Math.Max(maxres, res);

		return maxres;
		
	}
}

//public class Progran
//{
//	public static void Main(string[] args)
//	{
//		int[] arr = { 0, 3, 2, 5, 4, 6, 1, 1 };
//		Solution sol = new Solution();
//		sol.LongestConsecutive(arr);
//	}
//}