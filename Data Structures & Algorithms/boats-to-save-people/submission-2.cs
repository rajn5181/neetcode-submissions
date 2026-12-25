public class Solution
{
	public int NumRescueBoats(int[] people, int limit)
	{
		Array.Sort(people);
		int left=0,right=people.Length-1;
		int boatCount = 0;
		while (left <= right)
		{
			int totalWeight = people[left] + people[right];
			if(totalWeight <= limit)
			{
				
				left++;
				right--;
			}
			else
			{
				if (people[left]<= people[right])
				{
					
					right--;
				}
				else
				{
					
					left++;
				}

			}
			boatCount++;

		}
		return boatCount;
	}
}