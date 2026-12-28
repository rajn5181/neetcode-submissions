public class Solution
{
	public int FindMin(int[] nums)
	{
		int left = 0, right = nums.Length - 1;
		while (left < right)
		{
			int mid = left + (right - left) / 2;
			
			if (nums[mid] > nums[right])
			{
				left = mid + 1;
			}
			else
			{
				right = mid;
			}
		}
		return nums[right];
	}
}






//public class Program
//{
//	public static void Main(string[] args)
//	{
//		Solution solution = new Solution();
//		int[] weight = { 2, 4, 6, 1, 3, 10 };
//		int day = 4;
//		solution.ShipWithinDays(weight, day);
//	}
//}