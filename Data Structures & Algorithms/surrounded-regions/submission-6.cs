public class Solution {
    char[][] board;
    int rows;
    int cols;
    bool[,] pos;
    int[][] dxns = {
        [1,0],
        [0,1],
        [-1,0],
        [0,-1]
    };
    public void Solve(char[][] board) {
        this.board=board;
        rows=board.Length;
        cols=board[0].Length;
        pos = new bool[rows,cols];

        for(int i=0;i<rows;i++){
            dfs(i,0);
        }
        for(int i=0;i<rows;i++){
            dfs(i,cols-1);
        }
        for(int j=0;j<cols;j++){
            dfs(0,j);
        }
        for(int j=0;j<cols;j++){
            dfs(rows-1,j);
        }

        for(int i=0;i<rows;i++){
            for(int j=0;j<cols;j++){
                if(!pos[i,j])
                    board[i][j]='X';
            }
        }
    }

    public void dfs(int i, int j){
        if(board[i][j]=='X' || pos[i,j])
            return;
        pos[i,j]=true;
        foreach(int[] dxn in dxns){
            int newi = i+dxn[0];
            int newj = j+dxn[1];
            if(newi<0||newj<0||newi>=rows||newj>=cols)
                continue;
            dfs(newi,newj);
        }
    }
}
