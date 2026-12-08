public class Solution {
    bool result = false;

    public bool Exist(char[][] board, string word) {
        var wordArr = word.ToCharArray();
        bool[,] visited = new bool[board.Length,board[0].Length];
        for(int i=0;i<board.Length;i++){
            for(int j=0;j<board[0].Length;j++){
                if(result) return result;
                if(wordArr[0]==board[i][j])
                    search(i,j,0,board,wordArr,visited);
            }
        }
        return result;
    }

    public void search(int i, int j, int idx, char[][] board, char[] word, bool[,] visited){
        if(result) return;
        if(board[i][j] != word[idx] || visited[i,j]==true){
            return;
        }
        if(idx==word.Length-1){
            result = true;
            return;
        }
        if(word[idx]==board[i][j]){
            visited[i,j] = true;
            if(i+1<board.Length && idx+1<word.Length)
                search(i+1,j,idx+1,board,word,visited);
            if(i>0 && idx+1<word.Length)
                search(i-1,j,idx+1,board,word,visited);
            if(j+1<board[0].Length && idx+1<word.Length)
                search(i,j+1,idx+1,board,word,visited);
            if(j>0 && idx+1<word.Length)
                search(i,j-1,idx+1,board,word,visited);
            visited[i,j] = false;
        }
    }
}
