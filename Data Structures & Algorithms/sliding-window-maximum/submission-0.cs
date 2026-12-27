public class Solution
{
	public int[] MaxSlidingWindow(int[] nums, int k)
	{
		int left = 0;
		LinkedList<int> dequ=new LinkedList<int>();
		List<int> result = new List<int>();
		for(int right = 0; right < nums.Length; right++)
		{
			while(dequ.Count > 0 && nums[dequ.Last.Value] <= nums[right])
			{
				dequ.RemoveLast();
			}
			dequ.AddLast(right);
			if (right - left + 1 > k)
			{
				left++;
			}
			if (dequ.First.Value < left)
			{
				dequ.RemoveFirst();
			}
			if (right - left + 1 == k)
			{
				int currMax = nums[dequ.First.Value];
				result.Add(currMax);
			}
			
		}
		return result.ToArray();
	}
}



//public class Program
//{
//	public static void Main(string[] args)
//	{
//		string s1 = "adc", s2 = "dcda";
//		Solution solution = new Solution();
//		solution.CheckInclusion(s1,s2);
//	}
//}