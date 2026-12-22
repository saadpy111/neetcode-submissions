public class Solution {
    public int[] TwoSum(int[] nums, int target)
    {
        Dictionary<int,int> dic = new Dictionary<int,int>();
         for(int i = 0 ; i < nums.Length ; i++)
         {
            int complement  = target - nums[i];
            if(! dic.ContainsKey(complement))
               dic[nums[i]] = i;
            else
              return new int[2] {dic[complement] , i};   
         }
         return new int[2];
    }
}
