public class Solution {
    int[][] grid;
    public int MaxAreaOfIsland(int[][] grid) {
        this.grid=grid;
        int result = 0;
        for(int i=0;i<grid.Length;i++){
            for(int j=0;j<grid[i].Length;j++){
                if(grid[i][j]==1)
                    result=Math.Max(result,Dfs(i,j));
            }
        }
        return result;
    }
    public int Dfs(int i, int j){
        if(i<0 || j<0 ||
            i>=grid.Length || j>=grid[i].Length ||
            grid[i][j]==0){
            return 0;
        }
        
        grid[i][j]=0;
                
        return 1+
            Dfs(i+1,j)+
            Dfs(i,j+1)+
            Dfs(i-1,j)+
            Dfs(i,j-1);
    }
}
