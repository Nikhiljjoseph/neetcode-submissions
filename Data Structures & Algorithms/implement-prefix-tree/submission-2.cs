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

public class PrefixTree {
    public Node words;
    
    public PrefixTree() {
        words = new Node();
    }
    
    public void Insert(string word) {
        var temp = words;
        foreach(char c in word){
            if(!temp.next.ContainsKey(c))
                temp.next.Add(c,new Node(c));              
            temp=temp.next[c];
        }
        temp.isEnd = true;
    }
    
    public bool Search(string word) {
        var temp = words;
        foreach(char c in word){
            if(temp.next.ContainsKey(c))
                temp=temp.next[c];
            else
                return false;
        }
        if(temp.isEnd == true)
            return true;
        return false;
    }
    
    public bool StartsWith(string prefix) {
        var temp = words;
        foreach(char c in prefix){
            if(temp.next.ContainsKey(c))
                temp=temp.next[c];
            else
                return false;
        }
        return true;
    }
}
