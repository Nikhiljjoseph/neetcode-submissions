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

public class WordDictionary {
    public Node words;
    public bool result;

    public WordDictionary() {
        words=new Node();
    }
    
    public void AddWord(string word) {
        var temp = words;
        foreach(char c in word){
            if(!temp.next.ContainsKey(c))
                temp.next.Add(c, new Node(c));
            temp=temp.next[c];
        }
        temp.isEnd=true;
    }
    
    public bool Search(string word) {
        result=false;
        Dfs(0, words, word);
        return result;
    }

    public void Dfs(int idx, Node temp, string word){
        if(idx==word.Length){
            result=temp.isEnd;
            return;
        }
        char c = word[idx];
        if(c=='.'){
            foreach(Node child in temp.next.Values){
                Dfs(idx+1,child,word);
            }
        }
        if(temp.next.ContainsKey(c)){
            temp=temp.next[c];
            Dfs(idx+1,temp,word);
        }
    }
}
