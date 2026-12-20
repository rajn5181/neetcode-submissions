public class Solution
{
	public int[] ProductExceptSelf(int[] nums)
	{
		int n=nums.Length;
		int[] leftProd= new int[n+1];
		int[] rightProd = new int[n + 1];
		Array.Fill(leftProd, 1);
		Array.Fill(rightProd, 1);
		for(int i=1; i<=n; i++)
		{
			leftProd[i] = nums[i-1] *leftProd[i-1];
		}
		for(int i=n-1; i>=0; i--)
		{
			rightProd[i] =nums[i]*rightProd[i+1];
		}
		List<int> result = new List<int>();		
		for(int j= 0;  j<n; j++)
		{
			int val = leftProd[j] * rightProd[j+1];
			result.Add(val);
		}
		return result.ToArray();
		
	}
}