public class Solution {
    public int[] ProductExceptSelf(int[] nums)
    {
        int length = nums.Length;
        int[] prefix_list = new int[length];
        int prefix = 1;
        int suffix = 1;
        for(int i =0 ; i < length ; i++)
        {
             prefix_list[i] = prefix;
             prefix *=nums[i]; 
        }
        var res = new int[length];
        for(int i = length-1 ; i>=0 ; i--)
        {
            res[i] = suffix*prefix_list[i];
            suffix*=nums[i];
        }
 
       return res;
    }
}
