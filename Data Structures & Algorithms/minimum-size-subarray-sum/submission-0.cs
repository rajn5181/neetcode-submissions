public class Solution
{
	public int MinSubArrayLen(int target, int[] nums)
	{
		int len=nums.Length;
		int right = 0;
		int maxlen = int.MaxValue;
		int curr_sm = 0;
		for(int left=0; left<len; left++)
		{
			curr_sm += nums[left];
			while(curr_sm >= target)
			{
				maxlen=Math.Min(maxlen, left-right+1);
				curr_sm -= nums[right];
				right++;
			}

		}
		return maxlen != int.MaxValue ? maxlen : 0;
	}
}