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
        var subsetR = new List<int>(subset);
        subset.Add(nums[index]);
        var subsetL = new List<int>(subset);
        dfs(index+1,nums,subsetL);
        dfs(index+1,nums,subsetR);
    }
}
