public class Solution
{
	public bool SearchMatrix(int[][] matrix, int target)
	{
		for (int i = 0; i < matrix.Length; i++)
		{
			int indx =Array.BinarySearch(matrix[i], target);
			if (indx >= 0)
			{
				return true;
			};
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