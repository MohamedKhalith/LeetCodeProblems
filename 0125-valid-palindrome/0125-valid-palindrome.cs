using System.Text.RegularExpressions;
public class Solution {
    public bool IsPalindrome(string s) {
        s= Regex.Replace(s,@"[^a-zA-Z0-9]","").ToLower();
        char[] character = new char[s.Length];

        for(int i=0;i<s.Length;i++){
            character[i] = s[s.Length-1-i];
        }
        if(s.Equals(new string(character))){
            return true;
        }
        else{
            return false;
        }
    }
}