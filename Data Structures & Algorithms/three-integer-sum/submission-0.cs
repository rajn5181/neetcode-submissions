
public class ListComparer : IEqualityComparer<List<int>>
{
	public bool Equals(List<int>? x, List<int>? y)
	{
		if (x == null || y == null) return x == y;
		return x.SequenceEqual(y);
	}

	public int GetHashCode(List<int> obj)
	{
		var hash = new HashCode();
		foreach (int num in obj)
		{
			hash.Add(num);
		}
		return hash.ToHashCode();
	}
}
public class Solution
{
	public List<List<int>> ThreeSum(int[] nums)
	{
		Array.Sort(nums);
		int len=nums.Length;
		HashSet<List<int>> res= new HashSet<List<int>>(new ListComparer());
		for(int i=0; i<nums.Length; i++)
		{
			int targetSm = -nums[i];
			int left = 0;
			int right = len - 1;
			while(left < right)
			{
				int reqsm = nums[left]+nums[right];
				if(reqsm == targetSm &&i!=left && left!=right && right != i)
				{
					var ls= new List<int>{ nums[i], nums[left], nums[right] };
					ls.Sort();
					res.Add(ls);
				}
				if(reqsm> targetSm)
				{
					right--;
				}
				else
				{
					left++;
				}
			}
		}
		return res.ToList();
		
	}
}


/*
 * a+b+c==0
 * b+c=-a
 * targtet= -a
 * 
 */

