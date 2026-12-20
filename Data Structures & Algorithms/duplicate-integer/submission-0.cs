public class Solution {
    public bool hasDuplicate(int[] nums)
    {
        Dictionary<int,int> lookups =  new Dictionary<int,int>();

        foreach(var num in nums)
        {
            if(lookups.ContainsKey(num))
            lookups[num]++;
            else
             lookups.Add(num,1);
        }
        foreach(var lookup in lookups)
        {
            if(lookup.Value > 1)
            return true;
        }
        return false;
    }
}