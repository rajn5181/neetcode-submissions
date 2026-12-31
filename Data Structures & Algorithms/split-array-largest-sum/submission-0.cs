public class Solution
{
	private int MinSplit(int[] arr, int maxsm)
	{
		int curr_sm = 0;
		int maxSplit = 1;
		for (int i = 0; i < arr.Length; i++)
		{
			if (curr_sm + arr[i] <= maxsm)
			{
				curr_sm += arr[i];
				
			}
			else
			{
				maxSplit += 1;
				curr_sm = arr[i];				

			}
		}
		
		return maxSplit;
	}
	public int SplitArray(int[] nums, int k)
	{
		int left = nums.Max(), right = nums.Sum();
		int ans = int.MaxValue;
		while (left <= right)
		{
			int mid = left + (right - left) / 2;
			if (MinSplit(nums, mid) <= k)
			{
				right = mid - 1;
				ans = Math.Min(ans,mid);
			}
			else
			{
				left = mid + 1;
			}
		}
		return ans;

	}
}






//public class Program
//{
//	public static void Main(string[] args)
//	{
//		Solution solution = new Solution();
//		int[] nums = { 2, 4, 10, 1, 5 };
//		int target = 2;
//		solution.SplitArray(nums, target);
//	}
//}