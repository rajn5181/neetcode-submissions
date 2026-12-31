public class Solution
{
	public int[] MergeArray(int[] arr1, int[] arr2)
	{
		int n1 = arr1.Length;
		int n2 = arr2.Length;

		int[] temp = new int[n1+n2];
		int i=0,j=0;
		int indx = 0;
		while(i<n1 && j < n2)
		{
			if (arr1[i]<arr2[j])
			{
				temp[indx] = arr1[i];
				i++;
			}
			else
			{
				temp[indx] = arr2[j];
				j++;
			}
			indx++;
		
		}
		while (i < n1)
		{
			temp[indx] = arr1[i];
			i++;
			indx++;
		}
		while(j< n2)
		{
			temp[indx] = arr2[j];
			j++;
			indx++;
		}
		return temp;
	}
	public double FindMedianSortedArrays(int[] nums1, int[] nums2)
	{
		int[] arr= MergeArray(nums1, nums2);
		int mid = arr.Length / 2;
		if (arr.Length % 2 != 0)
		{
			return Convert.ToDouble(arr[mid]);
		}
		else
		{
			return (arr[mid] + arr[^(mid + 1)]) / 2.0;
		}
	}
}






//public class Program
//{
//	public static void Main(string[] args)
//	{
//		Solution solution = new Solution();
//		int[] nums1 = { 1, 2 };
//		int[] nums2 = { 3 };
//		solution.FindMedianSortedArrays(nums1, nums2);
//	}
//}