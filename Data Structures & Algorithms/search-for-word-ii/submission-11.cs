public class Node{
    public char c;
    public bool isEnd;
    public Dictionary<char,Node> next;
    public Node(char c='\0', bool isEnd=false){
        this.c=c;
        this.isEnd=isEnd;
        next=new Dictionary<char,Node>();
    }
}

public class Solution {
    public List<string> result = new List<string>();
    public List<string> FindWords(char[][] board, string[] words) {
        Node woTrie = new Node();
        var visited = new bool[board.Length,board[0].Length];
        foreach(string word in words){
            var wordArr=word.ToArray();
            DrawTree(0,wordArr,woTrie);
        }
        for(int i=0;i<board.Length;i++){
            for (int j=0;j<board[0].Length;j++){
                Dfs(i,j,board,visited,woTrie,new List<char>());
            }
        }
        return result;
    }

    public void DrawTree(int idx,char[] word, Node temp){
        if(idx>=word.Length){
            temp.isEnd=true;
            return;
        }
        char c=word[idx];
        if(!temp.next.ContainsKey(c))
            temp.next[c]=new Node(c);
        temp=temp.next[c];
        DrawTree(idx+1,word,temp);
    }

    public void Dfs(int i, int j, char[][] board, bool[,] visited, Node trie, List<char> s){
        if(i>=board.Length || j>=board[0].Length || i<0 || j<0 || visited[i,j])
            return;
        if(trie.next.ContainsKey(board[i][j])){
            visited[i,j]=true;
            trie=trie.next[board[i][j]];
            s.Add(board[i][j]);
            if(trie.isEnd==true){
                result.Add(new string(s.ToArray()));
                trie.isEnd=false;
            }
            if(i<board.Length-1 && !visited[i+1,j])
                Dfs(i+1,j,board,visited,trie,s);
            if(j<board[0].Length-1 && !visited[i,j+1])
                Dfs(i,j+1,board,visited,trie,s);
            if(i>0 && !visited[i-1,j])
                Dfs(i-1,j,board,visited,trie,s);
            if(j>0 && !visited[i,j-1])
                Dfs(i,j-1,board,visited,trie,s);
            s.RemoveAt(s.Count()-1);
            visited[i,j]=false;
        }
    }
}
