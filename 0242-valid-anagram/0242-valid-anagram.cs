public class Solution {
    public bool IsAnagram(string s, string t) {

        if(s.Length != t.Length){
            return false;
        }

        Dictionary<char,int> keyValuesPair = new Dictionary<char,int>();
        s = s.Replace(" ","").ToLower();
        t = t.Replace(" ","").ToLower();

        for(int i=0;i<s.Length;i++){
            if(keyValuesPair.ContainsKey(s[i])){
                keyValuesPair[s[i]]++;
            }
            else{
                keyValuesPair.Add(s[i],1);
            }
        }

        for(int i=0;i<t.Length;i++){
            if(keyValuesPair.ContainsKey(t[i])){
                keyValuesPair[t[i]]--;
            }
            else{
                return false;
            }
        }

        if(keyValuesPair.Values.All(value => value == 0)){
            return true;
        }
        else{
            return false;
        }
    }
}