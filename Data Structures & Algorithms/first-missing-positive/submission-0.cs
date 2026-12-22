public class Solution
{
	public int FirstMissingPositive(int[] nums)
	{
		Dictionary<int, int> map = new Dictionary<int, int>();
		int min_nm = 1;
		int mx_nm = int.MinValue;
		for (int i = 0; i < nums.Length; i++)
		{
			if (nums[i] > 0)
			{
				//min_nm = Math.Min(min_nm, nums[i]);
				mx_nm =Math.Max(mx_nm, nums[i]);
				if (map.ContainsKey(nums[i]))
				{
					map[nums[i]]++;
				}
				else
				{
					map.Add(nums[i],1);
				}
			}
		}
		for(int i=min_nm; i<=nums.Length; i++)
		{
			if (!map.ContainsKey(i))
			{
				return i;
			} 
		}
		return nums.Length + 1;
	}
}