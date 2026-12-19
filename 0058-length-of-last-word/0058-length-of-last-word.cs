public class Solution {
    public int LengthOfLastWord(string s) {
        int counter=0;
        s =s.TrimEnd();
        for(int i=s.Length-1;i>=0;i--){
            if(s[i]!=' '){
                counter++;
            }
            else{
                return counter;
            }
        }
        return counter;
    }
}