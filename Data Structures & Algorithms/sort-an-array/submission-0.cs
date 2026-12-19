public class Solution
{
	public void Merge(int[] nums,int left, int right,int mid)
	{		
		int l1 = mid - left+1;
		int l2 = right - mid;
		int[] Leftarr= new int[l1];
		int[] rightarr = new int[l2];		
		for(int i = 0; i < l1; i++)
		{
			Leftarr[i]= nums[left+i];
		}

		for(int j=0; j< l2; j++)
		{
			rightarr[j]=nums[mid+1+j];
		}
		int k = left;
		int ii = 0;
		int jj = 0;
		while(ii<l1 && jj < l2)
		{
			if(Leftarr[ii]<=rightarr[jj])
			{
				nums[k]= Leftarr[ii];
				ii++;
				
			}
			else
			{
				nums[k]= rightarr[jj];
				jj++;
				
				
			}
			k++;
		}
		while (ii < l1)
		{
			nums[k] = Leftarr[ii];
			ii++; k++;
		}
		while(ii < l2)
		{
			nums[k] = rightarr[jj];
			jj++; k++;
		}

	}
	public int[] MergeSort(int [] nums,int left,int right)
	{
		int n=nums.Length;
		if (left<right)
		{
			int mid = left+(right-left)/2;
			MergeSort(nums, left, mid);
			MergeSort(nums,  mid+1,right);
			Merge(nums, left, right, mid);

		}
		return nums;
	}
	public int[] SortArray(int[] nums)
	{
		return MergeSort(nums, 0, nums.Length-1);
	}
	
}


