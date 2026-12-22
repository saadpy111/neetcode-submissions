public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs)
    {
        List<List<string>> res = new List<List<string>>();
        Dictionary<string,List<string>> dic  = new  Dictionary<string,List<string>>();
        foreach(var str in strs)
        {
          var sig  = Signature(str);
          if(!dic.ContainsKey(sig))
              dic[sig] = new List<string>(){str};
          else
          {
              dic[sig].Add(str);
          }    
        }
        foreach(var pair in dic)
        {
            res.Add(pair.Value);
        }
        return res;
    }


    public string Signature(string str)
    {
      int[] freq = new int[26];
      foreach(var c in str)
          freq[c - 'a']++;
      // index = c - 'a'   -> c = index + 'a' 
        StringBuilder sb = new StringBuilder();
        for(int i = 0 ; i < freq.Length ; i++)
        {
          if( (freq[i] > 0) )
          {
            var c = i + 'a' ;
            sb.Append(c);
            sb.Append(freq[i]);
          }
        }
        return sb.ToString();
    }
}
