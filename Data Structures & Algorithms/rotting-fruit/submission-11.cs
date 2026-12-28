public class Solution {
    public int OrangesRotting(int[][] grid) {
        int[][] dxns = {
            new int[] {1,0},
            new int[] {0,1},
            new int[] {-1,0},
            new int[] {0,-1}
        };

        int result = 0;
        int fresh = 0;
        Queue<(int,int)> queue = new Queue<(int,int)>();

        for(int i=0; i<grid.Length;i++){
            for(int j=0;j<grid[i].Length;j++){
                if(grid[i][j]==2)
                    queue.Enqueue((i,j));
                if(grid[i][j]==1)
                    fresh++;
            }
        }

        while(queue.Count>0 && fresh>0){
            int size=queue.Count;
            for(int k=0;k<size;k++){
            (int i,int j) = queue.Dequeue();
            foreach(int[] dxn in dxns){
                int newi = i+dxn[0];
                int newj = j+dxn[1];

                if(newi<0||newj<0||
                newi>=grid.Length||newj>=grid[newi].Length||
                grid[newi][newj]!=1)
                    continue;
                
                grid[newi][newj]=2;
                fresh--;
                queue.Enqueue((newi,newj));                
            }
            }
            result++;
        }

        return fresh==0?result:-1;
    }
}
