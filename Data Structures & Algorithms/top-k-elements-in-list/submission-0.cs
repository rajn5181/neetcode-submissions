public class Solution
{
	public int[] TopKFrequent(int[] nums, int k)
	{
		
		PriorityQueue<int,int> pq= new PriorityQueue<int, int> ();
		Dictionary<int,int> map= new Dictionary<int,int> ();
		foreach(int x in nums)
		{
			map[x]=map.GetValueOrDefault(x) + 1;
		}
		foreach(var (key,val) in map)
		{
			pq.Enqueue(key,-val);
		}
		List<int> res = new List<int> ();
		while (k>0)
		{
			pq.TryDequeue(out int ele, out int val);
			res.Add(ele);
			k--;
		}
		return res.ToArray ();

	}
}


