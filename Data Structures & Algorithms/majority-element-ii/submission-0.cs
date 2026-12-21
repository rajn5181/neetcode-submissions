public class Solution {
    public List<int> MajorityElement(int[] nums) {
        int n = nums.Length;
        int rqlen = n / 3;
        Dictionary<int, int> map = new Dictionary<int, int>();
        HashSet<int> res = new HashSet<int>();

        foreach (int nm in nums) {
            if (map.ContainsKey(nm)) {
                map[nm]++;
            } else {
                map.Add(nm, 1);
            }

            if (map[nm] > rqlen) {
                res.Add(nm);
            }
        }
        return res.ToList();
    }
}
