public class Solution {
    public int Search(int[] nums, int target)
    {
         int minIndex = IndexOfMin(nums);
         var leftIndex  = BinarySearch(nums , target , 0 , minIndex) ;
         var rightIndex = BinarySearch(nums , target , minIndex , nums.Length-1) ;
         return Math.Max(leftIndex , rightIndex);
    }
    public int IndexOfMin(int[] nums) 
    {
         int index = 0 ;
         int start = 0 ;
         int end = nums.Length-1;
         while(start <= end)
         {
            int mid = start + (end - start)/2;
            if(nums[start] <= nums[end])
            {
                index =  nums[start] < nums[index] ? start : index;
                break;
            }
            else
            {
                index = nums[end] < nums[index] ? end : index;
                if(nums[start] < nums[mid])
                 start = mid+1;
                else
                end = mid;
            }
         }
       return index;
    }
    public int BinarySearch (int[] nums , int target , int start , int end)
    {
       while(start <= end)
       {
           int mid = start + (end - start)/2;
           if(nums[mid] == target)
             return mid;
           if(nums[mid] < target)
            start = mid+1;
           else
            end = mid-1; 
       }
         return -1;
    }
}
