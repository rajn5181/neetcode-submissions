public class Solution
{
	public int MajorityElement(int[] nums)
	{
		int curr_elem = 0;
		int curr_cnt = 0;
		for(int i=0; i < nums.Length; i++)
		{
			if (curr_cnt == 0 || curr_elem == nums[i])
			{
				curr_elem = nums[i];
				curr_cnt++;
			}
			else
			{
				curr_cnt--;
			}
		}
		return curr_elem;
	}
}