public class Solution {
    public List<List<string>> result = new List<List<string>>();
    public bool IsPalindrome(string s){
        int i=0;
        int j=s.Length-1;
        while(i<j){
            if(s[i]==s[j]){
                i++;
                j--;
            }
            else
                return false;
        }
        return true;
    }
    public List<List<string>> Partition(string s) {
        List<string> res = new List<string>();
        dfs(0,s,res);
        return result;
    }
    public void dfs(int idx, string str, List<string> res){
        if(idx==str.Length){
            result.Add(new List<string>(res));
            return;
        }
        for(int i = 1; i<=str.Length-idx; i++){
            string s = str.Substring(idx,i);
            if(IsPalindrome(s)){
                res.Add(s);
                dfs(idx+i,str,res);
                res.RemoveAt(res.Count-1);
            }
        }
    }
}
