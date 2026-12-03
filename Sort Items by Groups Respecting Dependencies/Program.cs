namespace Sort_Items_by_Groups_Respecting_Dependencies
{
    public class Solution
    {
        private List<int> TopoSort(List<int>[] graph, int[] inDegree)
        {
            int count = graph.Length;
            var queue = new Queue<int>();
            var order = new List<int>(count);

            for (int i = 0; i < count; i++)
            {
                if (inDegree[i] == 0)
                {
                    queue.Enqueue(i);
                }
            }

            while (queue.Count > 0)
            {
                int curr = queue.Dequeue();
                order.Add(curr);
                foreach (int neighbor in graph[curr])
                {
                    if (--inDegree[neighbor] == 0)
                    {
                        queue.Enqueue(neighbor);
                    }
                }
            }

            return order.Count == count ? order : new List<int>();
        }

        public int[] SortItems(int n, int m, int[] group, IList<IList<int>> beforeItems)
        {
            int groupCount = m;
            for (int i = 0; i < n; i++)
            {
                if (group[i] == -1)
                {
                    group[i] = groupCount++;
                }
            }

            var itemGraph = new List<int>[n];
            var groupGraph = new List<int>[groupCount];
            var itemInDegree = new int[n];
            var groupInDegree = new int[groupCount];

            for (int i = 0; i < n; i++) itemGraph[i] = new List<int>();
            for (int g = 0; g < groupCount; g++) groupGraph[g] = new List<int>();

            for (int i = 0; i < n; i++)
            {
                int toGroup = group[i];
                foreach (int prev in beforeItems[i])
                {
                    itemGraph[prev].Add(i);
                    itemInDegree[i]++;

                    int fromGroup = group[prev];
                    if (fromGroup != toGroup)
                    {
                        groupGraph[fromGroup].Add(toGroup);
                        groupInDegree[toGroup]++;
                    }
                }
            }

            var groupOrder = TopoSort(groupGraph, groupInDegree);
            var itemOrder = TopoSort(itemGraph, itemInDegree);

            if (groupOrder.Count == 0 || itemOrder.Count == 0)
            {
                return Array.Empty<int>();
            }

            var groupedItems = new List<int>[groupCount];
            for (int g = 0; g < groupCount; g++) groupedItems[g] = new List<int>();

            foreach (int item in itemOrder)
            {
                groupedItems[group[item]].Add(item);
            }

            var ans = new int[n];
            int pos = 0;
            foreach (int g in groupOrder)
            {
                foreach (int item in groupedItems[g])
                {
                    ans[pos++] = item;
                }
            }

            return ans;
        }
    }
}
