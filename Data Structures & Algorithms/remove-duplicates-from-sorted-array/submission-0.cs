public class Solution
{
	public int RemoveDuplicates(int[] nums)
	{
		if (nums.Length == 1) return 1;
		int left = 0, right = 1;
		int cnt = 1;
		while(right<nums.Length)
		{
			if (nums[left]!=nums[right])
			{
				left++;
				nums[left]=nums[right];
				cnt++;
			}
			right++;
		}
		return cnt;
	}
}