public class Solution {
    int result = 0;
    char[][] grid;
    public int NumIslands(char[][] grid) {
        this.grid=grid;
        for(int i=0;i<grid.Length;i++){
            for(int j=0;j<grid[0].Length;j++){
                if(grid[i][j]=='1')
                    result++;
                Dfs(i,j);
            }
        }
        return result;
    }
    public void Dfs(int i, int j){
        if(grid[i][j]=='0')
            return;
        if(grid[i][j]=='1'){
            grid[i][j]='0';
            if(i+1<grid.Length && grid[i+1][j]=='1')
                Dfs(i+1,j);
            if(j+1<grid[i].Length && grid[i][j+1]=='1')
                Dfs(i,j+1);
            if(i>0 && grid[i-1][j]=='1')
                Dfs(i-1,j);
            if(j>0 && grid[i][j-1]=='1')
                Dfs(i,j-1);
        }
        
    }
}
