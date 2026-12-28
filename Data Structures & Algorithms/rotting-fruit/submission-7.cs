public class Solution {
    public int OrangesRotting(int[][] grid) {
        int[][] dxns = {
            new int[] {1,0},
            new int[] {0,1},
            new int[] {-1,0},
            new int[] {0,-1}
        };

        int result = 0;
        Queue<(int,int)> queue = new Queue<(int,int)>();
        bool flag=true;

        for(int i=0; i<grid.Length;i++){
            for(int j=0;j<grid[i].Length;j++){
                if(grid[i][j]==1)
                    flag=false;
            }
        }
        if(flag)    return 0;

        for(int i=0; i<grid.Length;i++){
            for(int j=0;j<grid[i].Length;j++){
                if(grid[i][j]==2)
                    queue.Enqueue((i,j));
            }
        }

        while(queue.Count>0){
            (int i,int j) = queue.Dequeue();
            foreach(int[] dxn in dxns){
                int newi = i+dxn[0];
                int newj = j+dxn[1];

                if(newi<0||newj<0||
                newi>=grid.Length||newj>=grid[newi].Length||
                grid[newi][newj]!=1)
                    continue;
                
                grid[newi][newj]=grid[i][j]+1;
                result=Math.Max(result,grid[newi][newj]);
                queue.Enqueue((newi,newj));                
            }
        }

        for(int i=0; i<grid.Length;i++){
            for(int j=0;j<grid[i].Length;j++){
                if(grid[i][j]==1)
                    return -1;
            }
        }

        return result-2;
    }
}
