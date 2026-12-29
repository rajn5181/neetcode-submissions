public class Solution
{
	private int BinarySearch(int[] arr,int target)
	{
		int left = 0, right = arr.Length - 1;
		while (left <= right)
		{
			int mid = left + (right - left) / 2;
			if (arr[mid] == target)
			{
				return mid;
			}
			else if (arr[mid] > target)
			{
				right = mid - 1;
			}
			else
			{
				left = mid + 1;
			}
		}
		return -1;
	}
	private int FindIndex(int[] arr)
	{
		int left=0, right=arr.Length-1;
		while (left < right)
		{
			int mid = left + (right - left) / 2;
			if (arr[mid] > arr[right])
			{
				left= mid + 1;
			}
			else
			{
				right = mid;
			}
		}
		return right;
	}
	public int Search(int[] nums, int target)
	{
		int pivotindx=FindIndex(nums);
		//Console.WriteLine(pivotindx);
		int leftindx = BinarySearch(nums[0..pivotindx], target);
		if(leftindx>=0 && nums[leftindx] == target)
		{
			return leftindx;
		}
		int rightindx = BinarySearch(nums[pivotindx..], target);
		if(rightindx>=0 && nums[pivotindx+rightindx] == target)
		{
			return rightindx+pivotindx;
		}
		return -1;

	}
}







//public class Program
//{
//	public static void Main(string[] args)
//	{
//		Solution solution = new Solution();
//		int[] nums = { 3, 4, 5, 6, 1, 2 };
//		int target = 1;
//		solution.Search(nums, target);
//	}
//}