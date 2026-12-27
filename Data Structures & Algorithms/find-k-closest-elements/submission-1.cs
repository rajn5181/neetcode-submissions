public class Solution
{
	public List<int> FindClosestElements(int[] arr, int k, int x)
	{
		int n=arr.Length;
		PriorityQueue<int,(int dist,int val)> pq= new PriorityQueue<int,(int dist, int val)>();
		for(int i=0; i < arr.Length; i++)
		{
			pq.Enqueue(arr[i], (-Math.Abs(arr[i] - x), -arr[i]));
		}
		while(pq.Count > k)
		{
			pq.Dequeue();
		}
		List<int> result = new List<int>();
		while(pq.Count > 0)
		{
			result.Add(pq.Dequeue());
		}
		return result.OrderBy(x=>x).ToList();

	}
}

//public class Program
//{
//	public static void Main(string[] args)
//	{
//		string s1 = "adc", s2 = "dcda";
//		Solution solution = new Solution();
//		solution.CheckInclusion(s1,s2);
//	}
//}