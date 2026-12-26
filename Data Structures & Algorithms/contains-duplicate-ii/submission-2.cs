public class Solution
{
	public bool ContainsNearbyDuplicate(int[] nums, int k)
	{
		Dictionary<int,int> map=new Dictionary<int,int>();
		for(int i=0; i < nums.Length; i++)
		{
			if (map.ContainsKey(nums[i]))
			{
				int lastIndexVisited=map[nums[i]];
				if (Math.Abs(lastIndexVisited - i) <= k)
				{
					return true;
				}
				map[nums[i]] = i;
			}
			else
			{
				map.Add(nums[i], i);
			}
		}
		return false;
	}
}
