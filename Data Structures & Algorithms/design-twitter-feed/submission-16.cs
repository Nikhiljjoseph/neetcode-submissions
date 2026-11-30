public class TreeNode{
    public int val;
    public int time;
    public TreeNode next;
    public TreeNode(int val = 0, int time = 0, TreeNode next = null){
        this.val = val;
        this.time = time;
        this.next = next;
    }
}

public class Twitter {
    Dictionary<int,TreeNode> posts;
    Dictionary<int,List<int>> follow;
    int time;

    public Twitter() {
        posts = new Dictionary<int,TreeNode>();
        follow = new Dictionary<int,List<int>>();
        time = 0;
    }
    
    public void PostTweet(int userId, int tweetId) {
        TreeNode tweet = new TreeNode(tweetId, ++time);
        if(posts.ContainsKey(userId))
            tweet.next=posts[userId];
        posts[userId]=tweet;
    }
    
    public List<int> GetNewsFeed(int userId) {
        PriorityQueue<TreeNode,int> pq = new PriorityQueue<TreeNode,int>();
        List<int> result = new List<int>(10);
        if(posts.ContainsKey(userId))
            pq.Enqueue(posts[userId],-posts[userId].time);
        if(follow.ContainsKey(userId)){
            List<int> followers = follow[userId];
            foreach(var id in followers){
                if(posts.ContainsKey(id))
                    pq.Enqueue(posts[id],-posts[id].time);
            }
        }

        while(pq.Count > 0 && result.Count < 10){
            TreeNode tweet = pq.Dequeue();
            result.Add(tweet.val);
            if(tweet.next != null)
                pq.Enqueue(tweet.next,-tweet.next.time);
        }

        return result;
    }
    
    public void Follow(int followerId, int followeeId) {
        if(!follow.ContainsKey(followerId))
            follow[followerId]=new List<int>();
        if(!follow[followerId].Contains(followeeId))
            follow[followerId].Add(followeeId);
    }
    
    public void Unfollow(int followerId, int followeeId) {
        if(follow.ContainsKey(followerId))
            follow[followerId].Remove(followeeId);
    }
}
