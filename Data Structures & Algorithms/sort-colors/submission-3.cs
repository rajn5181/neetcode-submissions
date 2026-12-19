public class Solution
{
	public void SortColors(int[] nums)
	{
		int i = 0;
		int j = 0;
		int k = nums.Length - 1;
		while(j<= k)
		{
			if (nums[j] == 0)
			{
				(nums[i], nums[j]) = (nums[j], nums[i]);
				i++;
				j++;
			}
			else if(nums[j] == 2){
				(nums[j], nums[k]) = (nums[k], nums[j]);
				k--;
			}
			else {
				j++;
			}
			
		}
	}
}