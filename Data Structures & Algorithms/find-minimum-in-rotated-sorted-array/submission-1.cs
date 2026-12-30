public class Solution {
    public int FindMin(int[] nums) 
    {
         int start = 0 ; 
         int end   = nums.Length-1;
         int min = int.MaxValue;
         while(start <= end)
         {
            int mid = (start + end) / 2;
            if(nums[start] <= nums[end])
            {
                min = Math.Min(nums[start] , min);
                if(nums[start] == nums[end])
                  break;
                end = mid;
            }
            else
            {
                 min = Math.Min(nums[end] , min);
                if(nums[start] >= nums[mid])
                     end = mid;                    
                else
                     start = mid;
            }
         } 
        return min;
    }
}
