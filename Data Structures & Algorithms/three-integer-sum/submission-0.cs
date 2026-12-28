public class Solution {
    public List<List<int>> ThreeSum(int[] nums) 
    {
        var res = new List<List<int>>();
        int l = nums.Length;
        if(l < 3 )
           return res;
        Dictionary<int,List<int>> dic = new Dictionary<int,List<int>>();
        for(int i = 0 ; i < l ; i++)
        {
            if(!dic.ContainsKey(nums[i]))
                dic[nums[i]] = new List<int>();
            dic[nums[i]].Add(i);  
        }
        for(int i = 0 ; i < l-2 ; i++)
        {
            int num1 = nums[i];
            for(int j = i+1 ; j < l ; j++ )
            {
                  int  num2 = nums[j];
                  int  sub = -(num1 + num2);
                  if(dic.ContainsKey(sub))
                  {
                  var  num3Indecies = dic[sub];
                  var  num3Index = num3Indecies
                             .Where(ind => (ind != i) && (ind != j))
                             .Select(ind => (int?)ind)
                             .FirstOrDefault() ?? -1;
                  if(num3Index != -1)
                  {
                      var num3 = nums[num3Index];
                      var newlist = new List<int>(){num1,num2,num3};
                      var exists = res.Any(
                            list => (list.OrderBy(n=>n))
                                .SequenceEqual(newlist.OrderBy(x=>x)) 
                         );
                       if(!exists)  
                      res.Add(newlist);
                  }   
                  }
            }
         
        }
           return res;   
        
    }
}
