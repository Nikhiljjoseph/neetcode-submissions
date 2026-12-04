public class Solution {
    List<List<int>> result = new List<List<int>>();
    public List<List<int>> Permute(int[] nums) {
        var numsList = new List<int>(nums);
        dfs(numsList,new List<int>());
        return result;
    }

    public void dfs(List<int> numsList, List<int> list){
        if(numsList.Count == 0){
            result.Add(new List<int>(list));
            return;
        }
        for(int i=0;i<numsList.Count;i++){
            int num = numsList[i];
            list.Add(num);
            numsList.RemoveAt(i);
            dfs(numsList,list);
            list.RemoveAt(list.Count-1);
            numsList.Insert(i,num);
        }
        return;
    }
}
