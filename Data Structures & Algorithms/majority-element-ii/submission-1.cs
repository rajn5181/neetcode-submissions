public class Solution {
    public List<int> MajorityElement(int[] nums) {
        int n=nums.Length;
        int maxfq=n/3;
        int num1=0,num2=0;
        int cnt1=0, cnt2=0;
        for(int i=0; i<n; i++){
            if(num1==nums[i]){
                cnt1++;
                
            }
            else if(num2==nums[i]){
                cnt2++;                
            }
            else{
                if(cnt1==0){
                    num1=nums[i];
                    cnt1=1;
                }
                else if(cnt2==0){
                    num2=nums[i];
                    cnt2=1;
                }
                else if(num1!=nums[i] && num2!=nums[i]){
                    cnt1--;
                    cnt2--;
                }
            }
        }
        cnt1=0;
        cnt2=0;
        for(int j=0; j<nums.Length;j++){
            if(nums[j]==num1){
                cnt1++;
            }
            if(nums[j]==num2){
                cnt2++;
            }

        }  
        List<int> res= new List<int>();
        if(cnt1>maxfq){
            res.Add(num1);
        }
        if(cnt2>maxfq){
            res.Add(num2);
        }    
        return res;
    }
}