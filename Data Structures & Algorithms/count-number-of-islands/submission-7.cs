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
        if(i<0 || j<0 ||
            i>=grid.Length || j>=grid[i].Length ||
            grid[i][j]=='0')
            return;

        grid[i][j]='0';
            Dfs(i+1,j);
            Dfs(i,j+1);
            Dfs(i-1,j);
            Dfs(i,j-1);
    }
}
