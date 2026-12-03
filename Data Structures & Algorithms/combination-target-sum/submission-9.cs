public class Solution {
    List<List<int>> result = new List<List<int>>();
    public List<List<int>> CombinationSum(int[] nums, int target) {
        dfs(0,nums,target,new List<int>());
        return result;
    }
    public void dfs(int idx, int[]nums, int target, List<int> list){
        if(idx>=nums.Length || target<0)
            return;
        if(target==0){
            result.Add(new List<int>(list));
            return;
        }
        list.Add(nums[idx]);
        dfs(idx,nums,target-nums[idx],list);
        list.RemoveAt(list.Count - 1);
        dfs(idx+1,nums,target,list);
    }
}
