public class Solution
{
	public int[] TwoSum(int[] numbers, int target)
	{
		int left = 0, right = numbers.Length - 1;
		int len = numbers.Length;
		while(left < right)
		{
			if(numbers[left] + numbers[right]<target)
			{
				left++;
			}
			else if (numbers[left] + numbers[right] > target)
			{
				right--;
			}
			else
			{
				return new int[] {left+1,right+1};
			}
		}
		return new int[] { }; 
	}
}
