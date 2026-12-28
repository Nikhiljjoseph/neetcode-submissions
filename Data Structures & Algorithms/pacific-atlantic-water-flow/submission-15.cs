public class Solution {
    int[][] heights;
    bool[,] pacific;
    bool[,] atlantic;
    int[][] dxns = {
        [1,0],
        [0,1],
        [-1,0],
        [0,-1]
    };

    public List<List<int>> PacificAtlantic(int[][] heights) {
        List<List<int>> result = new List<List<int>>();
        this.heights=heights;
        int rows = heights.Length;
        int cols = heights[0].Length;
        pacific = new bool[rows,cols];
        atlantic = new bool[rows,cols];

        for(int i=0;i<rows;i++){
            dfs(i,0,pacific);
        }
        for(int j=0;j<cols;j++){
            dfs(0,j,pacific);
        }
        for(int i=0;i<rows;i++){
            dfs(i,cols-1,atlantic);
        }
        for(int j=0;j<cols;j++){
            dfs(rows-1,j,atlantic);
        }

        for(int i=0;i<rows;i++){
            for(int j=0;j<cols;j++){
                if(pacific[i,j] && atlantic[i,j])
                    result.Add(new List<int> {i,j});
            }
        }

        return result;
    }

    public void dfs(int i, int j, bool[,] check){
        if(check[i,j])
            return;

        check[i,j]=true;

        foreach(int[] dxn in dxns){
            int newi = i+dxn[0];
            int newj = j+dxn[1];

            if(newi<0 || newj<0 ||
            newi>=heights.Length || newj>=heights[0].Length ||
            heights[newi][newj] < heights[i][j])
                continue;
            
            dfs(newi,newj,check);
        }
    }
}
