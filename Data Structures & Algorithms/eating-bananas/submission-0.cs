public class Solution
{
	private long Mintimetoeat(int[] arr, int speed)
	{
		long minTimeToTake = 0;
		for (int i = 0; i < arr.Length; i++)
		{
			minTimeToTake += ((long)arr[i] + speed - 1) / speed;

		}
		return minTimeToTake;

	}
	public int MinEatingSpeed(int[] piles, int h)
	{
		int left = 1, right = piles.Max();
		
		while (left < right)
		{
			int mid=left+(right-left)/2;
			if (Mintimetoeat(piles, mid) <= h)
			{
				right = mid;
			}
			else
			{
				left= mid + 1;
			}
		}
		return left;
	}
}


//public class Program
//{
//	public static void Main(string[] args)
//	{
//		Solution solution = new Solution();
//		int[] piles = { 1, 4, 3, 2 };
//		int h = 9;
//		solution.MinEatingSpeed(piles, h);
//	}
//}