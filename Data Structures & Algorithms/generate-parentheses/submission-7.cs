public class Solution {
    public List<string> result = new List<string>();  
    public List<string> GenerateParenthesis(int n) {
        dfs(0,0,n,new List<char>());
        return result;
    }
    public void dfs(int cleanB, int bCount, int limit, List<char> list){
        if(cleanB==0 && bCount==limit){
            result.Add((string.Concat(list)));
            return;
        }
        if(bCount<limit){
            list.Add('(');
            dfs(cleanB+1,bCount+1,limit,list);
            list.RemoveAt(list.Count - 1);
        }
        if(cleanB!=0){
            list.Add(')');
            dfs(cleanB-1,bCount,limit,list);
            list.RemoveAt(list.Count - 1);
        }
    }
}
