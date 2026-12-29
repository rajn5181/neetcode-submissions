public class Solution
{
	private bool BinarySearch(int[] arr,int target,int left,int right)
	{
		while (left <= right)
		{
			int mid = left + (right - left) / 2;			
			if (arr[mid] == target)
			{
				return true;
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
		return false;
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
			else if(arr[mid] < arr[right])
			{
				right = mid;

			}
			else
			{
				if (arr[right - 1] > arr[right])
				{
					return right;
				}
				right--;
			}
		}
		return right;
	}
	public bool Search(int[] nums, int target)
	{
		int pivotindx=FindIndex(nums);
		//Console.WriteLine(pivotindx);
		
		return BinarySearch(nums, target, 0, pivotindx - 1) || BinarySearch(nums, target, pivotindx, nums.Length - 1);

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