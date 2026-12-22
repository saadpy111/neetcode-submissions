public class Solution {
    public int[] TwoSum(int[] nums, int target)
    {
        Dictionary<int,List<int>> dic = new Dictionary<int,List<int>>();

        for(int i  = 0 ; i< nums.Length ; i++)
        {
            if(! dic.ContainsKey(nums[i]) )
                dic[nums[i]] = new List<int>(){i};
            else 
                dic[nums[i]].Add(i);
        }
         for(int i  = 0 ; i< nums.Length ; i++)
         {
            int complement = target - nums[i] ;
              if( ! dic.ContainsKey(complement))
                  continue;
              else 
              {
                 var indicies_list = dic[complement];
                  foreach(var index2 in indicies_list )
                  {
                      if(index2 != i)
                        return new int[2]{i , index2};
                  }
              }    
         }
         return new int[2];
    }
}
