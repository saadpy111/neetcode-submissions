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
              if( ! dic.ContainsKey(target - nums[i]))
                  continue;
              else 
              {
                 var indicies_list = dic[target - nums[i]];
                 var index2  =  indicies_list.Where(x => (x != i)).ToList();
                 if(index2 != null  && index2.Count > 0)
                   return new int[2]{i , index2[0]};
              }    
         }
         return new int[2];
    }
}
