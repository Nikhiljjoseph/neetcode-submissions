public class Solution {
    List<List<int>> result = new List<List<int>>();
    public List<List<int>> CombinationSum2(int[] candidates, int target) {
        Array.Sort(candidates);
        dfs(0,candidates,target,new List<int>());
        return result;
    }

    public void dfs(int idx, int[] nums, int target, List<int> list){
        if(target==0){
            result.Add(new List<int>(list));
            return;
        }
        if(idx>=nums.Length || target<0)
            return;
        list.Add(nums[idx]);
        dfs(idx+1,nums,target-nums[idx],list);
        list.RemoveAt(list.Count - 1);
        int next=idx+1;
        while(next<nums.Length && nums[next]==nums[next-1])
            next++;
        dfs(next,nums,target,list);
    }
}
