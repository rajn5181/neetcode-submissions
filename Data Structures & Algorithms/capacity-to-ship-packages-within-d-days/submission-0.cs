public class Solution
{
	private int MinCaptcityOfWeight(int[] arr, int minWeight)
	{
		int mindays = 0;
		int currWeight = 0;
		for (int i = 0; i <arr.Length; i++)
		{
			if (currWeight + arr[i] <= minWeight)
			{
				currWeight += arr[i];
			}
			else
			{
				currWeight = arr[i];
				mindays++;
			}
		}
		if(currWeight<=minWeight)
		{
			mindays++;
		}
		return mindays;

	}
	public int ShipWithinDays(int[] weights, int days)
	{
		int left = weights.Max(), right = weights.Sum();
		while (left < right)
		{
			int mid=left+(right-left)/2;
			if (MinCaptcityOfWeight(weights, mid) <= days)
			{
				right = mid;
			}
			else
			{
				left = mid + 1;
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
//		int[] weight = { 2, 4, 6, 1, 3, 10 };
//		int day = 4;
//		solution.ShipWithinDays(weight, day);
//	}
//}