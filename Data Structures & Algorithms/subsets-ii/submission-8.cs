public class Solution {
    List<List<int>> result = new List<List<int>>();
    public List<List<int>> SubsetsWithDup(int[] nums) {
        Array.Sort(nums);
        dfs(0, nums, new List<int>());
        return result;
    }
    public void dfs(int idx, int[] nums, List<int> list){
        if(idx>=nums.Length){
            result.Add(new List<int>(list));
            return;
        }
        list.Add(nums[idx]);
        int next=idx+1;
        while(next<nums.Length && nums[next]==nums[next-1])
            next++;
        dfs(idx+1,nums,list);
        list.RemoveAt(list.Count-1);
        dfs(next,nums,list);
    }
}
