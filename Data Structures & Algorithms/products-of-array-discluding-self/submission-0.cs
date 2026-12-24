public class Solution {
    public int[] ProductExceptSelf(int[] nums)
    {
        int no_of_zeros = 0;
        int index_of_zero = -1;
        int[] res = new int[nums.Length];
        int product = 1;
        for(int i =0 ; i< nums.Length ; i++)
        {
             if(nums[i] == 0)
             {
                if(no_of_zeros == 1)
                  return new int[nums.Length];
               no_of_zeros++;
               index_of_zero = i;
             }
             else
             product*=nums[i];
        }
          if(index_of_zero > -1)
           {
             res[index_of_zero] = product;
             return res;
           }
        for(int i =0 ; i< nums.Length ; i++)
        {
           res[i] = product/nums[i];
        }
        return res;

        
    }
}
