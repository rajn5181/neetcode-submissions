public class Solution
{
	public int MaxProfit(int[] prices)
	{
		int buy = prices[0];
		int maxProfit = 0;
		for(int i=1; i < prices.Length; i++)
		{
			if (prices[i - 1] > prices[i])
			{
				int profit = prices[i - 1] - buy;
				if (profit > 0)
				{
					maxProfit += profit;
				}
				buy = prices[i];
			}

		}
		if (prices[prices.Length-1]-buy > 0)
		{
			maxProfit += prices[prices.Length - 1] - buy;
		}
		return maxProfit;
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