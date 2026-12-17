public class Solution {
    int result = 0;
    char[][] grid;
    public int NumIslands(char[][] grid) {
        this.grid=grid;
        for(int i=0;i<grid.Length;i++){
            for(int j=0;j<grid[0].Length;j++){
                Dfs(i,j,true);
            }
        }
        return result;
    }
    public void Dfs(int i, int j, bool isFirst){
        if(grid[i][j]=='0')
            return;
        if(grid[i][j]=='1'){
            if(isFirst)
                result++;
            isFirst=false;
            grid[i][j]='0';
            if(i+1<grid.Length && grid[i+1][j]=='1')
                Dfs(i+1,j,isFirst);
            if(j+1<grid[i].Length && grid[i][j+1]=='1')
                Dfs(i,j+1,isFirst);
            if(i>0 && grid[i-1][j]=='1')
                Dfs(i-1,j,isFirst);
            if(j>0 && grid[i][j-1]=='1')
                Dfs(i,j-1,isFirst);
        }
        
    }
}
