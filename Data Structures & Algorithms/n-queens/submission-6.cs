public class Solution {
    public List<List<string>> result = new List<List<string>>();
    public List<List<int>> rows = new List<List<int>>();
    public List<List<string>> SolveNQueens(int n) {
        HashSet<int> col = new HashSet<int>();
        HashSet<int> fd = new HashSet<int>();
        HashSet<int> rd = new HashSet<int>();
        Dfs(col,fd,rd,new List<int>(),n);
        Draw(rows,n);
        return result;
    }
    public void Dfs(HashSet<int> col,HashSet<int> fd,HashSet<int> rd,List<int> row,int n){
        if(row.Count == n){
            rows.Add(new List<int>(row));
            return;
        }
        for(int idx=0; idx<n; idx++){
        if(!col.Contains(idx) && !fd.Contains(idx+col.Count) && !rd.Contains(idx-col.Count)){
            col.Add(idx);
            fd.Add(idx+row.Count);
            rd.Add(idx-row.Count);
            row.Add(idx);
            Dfs(col,fd,rd,row,n);
            row.RemoveAt(row.Count-1);
            col.Remove(idx);
            fd.Remove(idx+row.Count);
            rd.Remove(idx-row.Count);
        }
        }
    }
    public void Draw(List<List<int>> rows, int n){
        if(rows.Count == 0) return;
        foreach(var row in rows){
            List<string> strings = new List<string>();
            foreach(int num in row){
                string s = string.Empty;
                for(int i=0;i<n;i++){
                    if(i==num)  s+='Q';
                    else    s+='.';
                }
                strings.Add(s);
            }
            result.Add(strings);
        }
    }
}
