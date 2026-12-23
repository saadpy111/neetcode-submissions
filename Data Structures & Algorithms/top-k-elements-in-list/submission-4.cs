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
      
     
        var dic_temp = new Dictionary<int , int>();
        for(int i = 0 ; i < k ; i++)
        {
                int mf_key = 0;
                int mf_value = 0;
             foreach(var pair in dic)
             {
                if(dic_temp.ContainsKey(pair.Key))
                continue;
                if(pair.Value > mf_value )
                {
                    mf_value = pair.Value;
                    mf_key =   pair.Key;
                }  
             }
             dic_temp[mf_key] = mf_value;

           
        }
        return dic_temp.Keys.ToArray();
        
    }
}
