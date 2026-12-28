public class Solution {
    public HashSet<(int,int)> pacificCheck = new HashSet<(int,int)>();
    public HashSet<(int,int)> atlanticCheck = new HashSet<(int,int)>();
    public List<(int,int)> pacific = new List<(int,int)>();
    public List<(int,int)> atlantic = new List<(int,int)>();
    public int[][] heights;

    public List<List<int>> PacificAtlantic(int[][] heights) {
        List<List<int>> result = new List<List<int>>();
        this.heights=heights;

        for(int i=0;i<heights.Length;i++){
            dfs(i,0,-1,true);
        }
        for(int j=0;j<heights[0].Length;j++){
            dfs(0,j,-1,true);
        }
        for(int i=0;i<heights.Length;i++){
            dfs(i,heights[0].Length-1,-1,false);
        }
        for(int j=0;j<heights[heights.Length-1].Length;j++){
            dfs(heights.Length-1,j,-1,false);
        }

        foreach((int i,int j) in pacific){
            if(atlanticCheck.Contains((i,j)))
                result.Add(new List<int> {i,j});
        }
        return result;
    }

    public void dfs(int i, int j, int height, bool isPacific){
        if(i<0||j<0||
        i>=heights.Length||j>=heights[0].Length||
        heights[i][j]<height)
            return;

        if(isPacific){
            if(pacificCheck.Contains((i,j)))
                return;
            pacificCheck.Add((i,j));
            pacific.Add((i,j));
        }else{
            if(atlanticCheck.Contains((i,j)))
                return;
            atlanticCheck.Add((i,j));
            atlantic.Add((i,j));
        }

        dfs(i-1,j,heights[i][j],isPacific);
        dfs(i+1,j,heights[i][j],isPacific);
        dfs(i,j-1,heights[i][j],isPacific);
        dfs(i,j+1,heights[i][j],isPacific);
    }
}
