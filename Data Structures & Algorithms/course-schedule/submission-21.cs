public class Node{
    public int val;
    public Dictionary<int,Node> next = new Dictionary<int,Node>();
    public Node(int val=0, Node next=null){
        this.val=val;
        if(next!=null)
            this.next[next.val]=next;
    }
}

public class Solution {
    public bool result = true;
    public bool CanFinish(int numCourses, int[][] prerequisites) {
        if (prerequisites.Length==0) return true;
        Dictionary<int,Node> map = new Dictionary<int,Node>();
        HashSet<int> check = new HashSet<int>();
        HashSet<int> visited = new HashSet<int>();

        for(int i=0; i<numCourses; i++){
            map[i] = new Node(i);
        }

        for(int j=0; j<prerequisites.Length; j++){
            int curr = prerequisites[j][0];
            int prereq = prerequisites[j][1];
            map[curr].next[prereq] = map[prereq];
        }

        foreach(Node node in map.Values){
            Dfs(node,check,visited);
        }
        return result;
    }

    public void Dfs(Node node, HashSet<int> check, HashSet<int> visited){
        if(!result) return;
        if(check.Contains(node.val)){
            result=false;
            return;
        }
        if(visited.Contains(node.val)) return;

        check.Add(node.val);
        foreach(var conn in node.next.Values){
            Dfs(conn,check,visited);
        }
        check.Remove(node.val);
        visited.Add(node.val);
    }
}
