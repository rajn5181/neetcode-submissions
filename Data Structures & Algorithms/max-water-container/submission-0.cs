public class Solution
{
	public int MaxArea(int[] heights)
	{
		int left=0,right=heights.Length-1;		
		int maxWater = int.MinValue;		
		while (left < right)
		{			
			int currWater = Math.Min(heights[left], heights[right]) *Math.Abs(right-left);

			maxWater = Math.Max(currWater, maxWater);
			if (heights[left] < heights[right])
			{
				left++;
			}
			else
			{
				right--;

			}
		}
		return maxWater;
	}
}