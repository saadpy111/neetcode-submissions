public class Solution {
    public int[] TwoSum(int[] nums, int target)
    {
        Dictionary<int,int> dic = new Dictionary<int,int>();
         for(int i = 0 ; i < nums.Length ; i++)
         {
            int complement  = target - nums[i];
            if(dic.TryGetValue(complement , out int index))
                   return new int[2] {index , i};   
            else
             dic[nums[i]] = i;
             
         }
         return new int[2];
    }
}
