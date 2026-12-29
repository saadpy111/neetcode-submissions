public class Solution {
    public List<List<int>> ThreeSum(int[] nums) 
    {
        int l = nums.Length;
        var res = new List<List<int>>();
        if(l < 3 )
           return res;
        Array.Sort(nums);  // -4 -1 -1 0 1 1 2
        for(int i = 0 ; i < l-2 ; i++)
        {
            if(i >0  && nums[i] == nums[i-1])
              continue;
           int left = i+1;
           int right = l-1;
           int target = -(nums[i]);
           while(left < right)
           {
          
               int twoSum = nums[left] + nums[right];
               if(twoSum > target)
               right--;
               else if(twoSum < target)
               left++;
               else
               {
                 res.Add(new List<int>(){nums[i] ,  nums[left] , nums[right]});
                 left++;
                 right--;
                 while(left < right && nums[left] == nums[left-1])
                 left++;
                 while(left < right && nums[right] == nums[right+1])
                 right--;
               }
              
           }
        }
        return res;
    }

}
