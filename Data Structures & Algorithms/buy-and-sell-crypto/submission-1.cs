public class Solution
{
	public int MaxProfit(int[] prices)
	{
		int buy = prices[0];
		int maxProfit = 0;
		for(int i = 1; i < prices.Length; i++)
		{
			if(prices[i] < prices[i-1])
			{
				maxProfit=Math.Max(maxProfit, prices[i-1]-buy);
				buy = Math.Min(buy, prices[i]);
			}
		}
		return Math.Max(maxProfit, prices[prices.Length-1]-buy);
	}
}
