public class Solution
{
	public int SubarraySum(int[] nums, int k)
	{
		Dictionary<int,int> map= new Dictionary<int,int>();
		map.Add(0, 1);
		int curr_sm = 0;
		int count = 0;
		foreach(int x in nums)
		{
			curr_sm += x;
			if (map.ContainsKey(curr_sm - k))
			{
				count += map[curr_sm - k];
			}
			if (map.ContainsKey(curr_sm))
			{
				map[curr_sm]++;
			}
			else
			{
				map.Add(curr_sm, 1);
			}
		}
		return count;
	}
}