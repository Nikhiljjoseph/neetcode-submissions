public class Solution {
    List<List<int>> result = new List<List<int>>();
    public List<List<int>> CombinationSum(int[] nums, int target) {
        dfs(0,nums,target,new List<int>());
        return result;
    }
    public void dfs(int idx, int[]nums, int target, List<int> list){
        int sum = 0;
        foreach(int num in list){
            sum += num;
        }
        if(idx>=nums.Length || sum>target)
            return;
        if(sum == target){
            result.Add(new List<int>(list));
            return;
        }
        list.Add(nums[idx]);
        dfs(idx,nums,target,list);
        list.RemoveAt(list.Count - 1);
        dfs(idx+1,nums,target,list);
    }
}
