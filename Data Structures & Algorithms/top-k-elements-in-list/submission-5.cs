public class Solution {
    public int[] TopKFrequent(int[] nums, int k) 
    {
        var dic = new Dictionary<int , int>();
        foreach(var num in nums)
        {
             if(!dic.ContainsKey(num))
               dic[num] = 1;
             else
               dic[num]++;  
        }
       // using freq array
       List<int>[] freq  = new List<int>[nums.Length+1];
       foreach(var pair in dic )
       {
           if(freq[pair.Value] == null)
               freq[pair.Value] = new List<int>();
           
            freq[pair.Value].Add(pair.Key);
       }

       int[] res = new int[k];
       int j = 0;
       for(int i = freq.Length-1 ; i >= 0 ; i-- )
       {
        if(freq[i] != null)
        {
            foreach(var num in freq[i])
            {
                res[j++] = num;
                if(j >= k)
                  return res;
                  
            }
        }
       }
      return res;

    }
}
