public class Solution {
    List<List<int>> result = new List<List<int>>();

    public List<List<int>> Subsets(int[] nums) {
        List<int> subset = new List<int>();
        dfs(0,nums,subset);
        return result;
    }

    public void dfs(int index, int[] nums, List<int> subset){
        if(index>=nums.Length){
            result.Add(new List<int>(subset));
            return;
        }
        subset.Add(nums[index]);
        dfs(index+1,nums,subset);
        subset.RemoveAt(subset.Count - 1);
        dfs(index+1,nums,subset);
    }
}
