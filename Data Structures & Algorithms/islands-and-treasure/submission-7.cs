public class Solution {
    public void islandsAndTreasure(int[][] grid) {
        Queue<(int,int)> queue = new Queue<(int,int)>();
        int[][] dxns = {
            new int[] {1,0},
            new int[] {0,1},
            new int[] {-1,0},
            new int[] {0,-1}
        };
        for(int i=0;i<grid.Length;i++){
            for(int j=0;j<grid[i].Length;j++){
                if(grid[i][j]==0)
                    queue.Enqueue((i,j));
            }
        }
        while(queue.Count>0){
            (int i, int j)=queue.Dequeue();
            foreach(int[] dxn in dxns){
                int newI = i+dxn[0];
                int newJ = j+dxn[1];

                if(newI<0 || newJ<0
                || newI>=grid.Length || newJ>=grid[newI].Length
                || grid[newI][newJ] != int.MaxValue)
                    continue;
                
                grid[newI][newJ] = grid[i][j]+1;
                queue.Enqueue((newI,newJ));
            }
        }
    }
}
