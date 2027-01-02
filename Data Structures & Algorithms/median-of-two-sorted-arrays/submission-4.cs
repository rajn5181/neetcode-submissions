using System.Runtime.CompilerServices;

public class Solution
{
	public double FindMedianSortedArrays(int[] nums1, int[] nums2)
	{
		return nums1.Length<=nums2.Length? CalcualteMedian(nums1, nums2) : CalcualteMedian(nums2,nums1);

		static double CalcualteMedian(int[] nums1, int[] nums2)
		{
			int n = nums1.Length, m = nums2.Length;
			int lefthalf = (n + m + 1) / 2;
			int left1 = 0, left2 = 0, right1 = 0, right2 = 0;
			int l = 0, r = n;
			while (l <= r)
			{
				int cut1 = l + (r - l) / 2;
				int cut2 = lefthalf - cut1;
				left1 = (cut1 == 0) ? int.MinValue : nums1[cut1 - 1];
				right1 = (cut1 == n) ? int.MaxValue : nums1[cut1];
				left2 = (cut2 == 0) ? int.MinValue : nums2[cut2 - 1];
				right2 = (cut2 == m) ? int.MaxValue : nums2[cut2];
				if (left1 <= right2 && left2 <= right1)
				{
					if ((n + m) % 2 != 0)
					{
						return Math.Max(left1, left2);
					}
					else
					{
						double median = (Math.Max(left1, left2) + Math.Min(right1, right2)) / 2.0;
						return median;
					}
				}
				else if (left1 > right2)
				{
					r = cut1 - 1;
				}
				else
				{
					l = cut1 + 1;
				}

			}
			return 0.0;
		}
	}
}
