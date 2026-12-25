public class Solution
{
	public int Trap(int[] height)
	{
		int[] leftArr=new int[height.Length+1];
		int[] rightArr=new int[height.Length+1];
		leftArr[0] = height[0];
		rightArr[height.Length-1] = height[height.Length-1];
		for(int i=1; i<height.Length; i++)
		{
			leftArr[i] = Math.Max(leftArr[i-1],height[i]);
		}
		for(int j=height.Length-2; j>=0; j--)
		{
			rightArr[j] = Math.Max(rightArr[j+1],height[j]);
		}
		int res = 0;
		for(int k=0; k<height.Length; k++)
		{
			res += ((Math.Min(leftArr[k], rightArr[k]) - height[k]));
		}
		return res;
	}
}
