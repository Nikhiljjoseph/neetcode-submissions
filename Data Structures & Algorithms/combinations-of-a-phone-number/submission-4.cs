public class Solution {
    public string[] map = {"","","abc","def","ghi","jkl","mno","pqrs","tuv","wxyz"};
    public List<string> result = new List<string>();
    public List<string> LetterCombinations(string digits) {
        if(digits.Length == 0)  return result;
        Dfs(digits,0,"");
        return result;
    }
    public void Dfs(string digits, int idx, string curr){
        if(curr.Length == digits.Length){
            result.Add(curr);
            return;
        }
        int mapind = digits[idx] - '0';
        for(int i=0;i<map[mapind].Length;i++){
            Dfs(digits,idx+1,curr+map[mapind][i]);
        }
    }
}
