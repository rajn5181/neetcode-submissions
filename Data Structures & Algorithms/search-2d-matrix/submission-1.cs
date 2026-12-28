public class Solution
{
	public int PotentailIndx(int[][] matrix,int target)
	{
		int left = 0, right = matrix.Length - 1;
		while(left <= right)
		{
			int mid = left + (right - left) / 2;
			if (matrix[mid][0] <= target && target <= matrix[mid][matrix[mid].Length - 1])
				{
					return mid;
			}
			else if (matrix[mid][0] < target)
			{
				left=mid + 1;
			}
			else
			{
				right=mid - 1;
			}
		}
		return -1;
	}
	public bool SearchMatrix(int[][] matrix, int target)
	{
		int indx=PotentailIndx(matrix, target);
		if (indx != -1)
		{
			return Array.BinarySearch(matrix[indx], target) >= 0;

		}
		return false;
	}
}


//public class Program
//{
//	public static void Main(string[] args)
//	{
//		Solution solution = new Solution();
//		int x = 13;
//		solution.MySqrt(x);
//	}
//}