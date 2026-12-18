/*
// Definition for a Node.
public class Node {
    public int val;
    public IList<Node> neighbors;

    public Node() {
        val = 0;
        neighbors = new List<Node>();
    }

    public Node(int _val) {
        val = _val;
        neighbors = new List<Node>();
    }

    public Node(int _val, List<Node> _neighbors) {
        val = _val;
        neighbors = _neighbors;
    }
}
*/

public class Solution { 
    public Dictionary<Node,Node> visited = new Dictionary<Node,Node>();
    public Node CloneGraph(Node node) {
        if(node==null)  return null;
        return Dfs(new Node(),node);
    }
    public Node Dfs(Node copy, Node og){
        if(visited.ContainsKey(og))
            return visited[og];
        copy.val=og.val;
        visited[og]=copy;
        foreach(Node node in og.neighbors){
            copy.neighbors.Add(Dfs(new Node(),node));
        }
        return copy;
    }
}
