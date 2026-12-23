public class Solution
{
	public void Rotate(int[] nums, int k)
	{
		int n=nums.Length;
		int[] res= new int[n];
		for(int i=0; i<n; i++)
		{
			if (i +k< n)
			{
				res[i+k]=nums[i];
			}
			else
			{
				res[(i+k)%n]=nums[i];
			}
		}
		for(int i=0; i < n; i++)
		{
			nums[i]=res[i];
		}
	}
}