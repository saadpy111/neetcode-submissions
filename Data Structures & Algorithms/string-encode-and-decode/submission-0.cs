public class Solution {

    public string Encode(IList<string> strs)
    {
        StringBuilder strings = new StringBuilder();
        StringBuilder key = new StringBuilder();
        int all_strings_length = 0 ; 
        foreach(var str in strs)
        {
            int str_length = str.Length;
            all_strings_length+=str_length;
            key.Append(str_length);
            key.Append(',');
            strings.Append(str);
        }
        key.Append(all_strings_length);
        return $"{strings}{key}";
    }

    public List<string> Decode(string s) 
    {
         var res = new List<string>(); 
         var string_length =  StringLength(s);
         var strings = s[0..string_length];
         var key = s[string_length..(s.Length)];
         var key_list = key.Split(',').ToList();
         int start_index = 0;
         for(int i = 0 ; i < key_list.Count -1 ; i++)
         {
            var str_length = int.Parse( key_list[i]);
            var str = strings.Substring(start_index , str_length);
            res.Add(str);
            start_index +=  str_length;
         }

        return res;
    }
    public int StringLength(string str)
    {
        var length = new StringBuilder(); 
        for(int i = str.Length-1 ; i>=0 ; i--)
        {
            if(str[i] == ',')
               break;
            length.Insert(0,str[i]);
        }
        return int.Parse(length.ToString());
    }
}
