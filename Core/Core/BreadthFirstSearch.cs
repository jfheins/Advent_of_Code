using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;

namespace Core
{
    /// <summary>
    ///     Prepares a breadth first search.
    /// </summary>
    /// <param name="comparer">Comparison function that determines node equality</param>
    /// <param name="expander">Callback to get the possible nodes from a source node</param>
    public class BreadthFirstSearch<TNode>(IEqualityComparer<TNode>? comparer, Func<TNode, IEnumerable<TNode>> expander) where TNode : notnull
    {
        public delegate void ProgressReporterCallback(int workingSetCount, int visitedCount);

        private readonly IEqualityComparer<TNode> _comparer = comparer ?? EqualityComparer<TNode>.Default;
        private readonly Func<TNode, IEnumerable<TNode>> _expander = expander;

        public bool PerformParallelSearch { get; set; } = true;

        [CanBeNull]
        public IPath<TNode>? FindFirst(TNode initialNode,
                                      Func<TNode, bool> targetPredicate,
                                      ProgressReporterCallback? progressReporter = null,
                                      int maxDepth = int.MaxValue)
        {
            var result = FindAll(initialNode, targetPredicate, progressReporter, 1, maxDepth);
            return result.FirstOrDefault();
        }

        [CanBeNull]
        public IPath<TNode>? FindFirst(TNode initialNode,
                                      Func<NodeWithPredecessor, bool> targetPredicate,
                                      ProgressReporterCallback? progressReporter = null,
                                      int maxDepth = int.MaxValue)
        {
            var result = FindAll2(initialNode, targetPredicate, progressReporter, 1, maxDepth);
            return result.FirstOrDefault();
        }

        [NotNull]
        public IList<IPath<TNode>> FindAll(TNode initialNode,
                                           Func<TNode, bool> targetPredicate,
                                           ProgressReporterCallback? progressReporter = null,
                                           int minResults = int.MaxValue,
                                           int maxDepth = int.MaxValue)
        {
            return FindAll2(initialNode, bfsnode => targetPredicate(bfsnode.Item), progressReporter, minResults, maxDepth);
        }

        /// <param name="maxDepth">Nodes farther than this many steps from the initial node are neither expanded nor reported.</param>
        [NotNull]
        public IList<IPath<TNode>> FindAll2(TNode initialNode,
                                           Func<NodeWithPredecessor, bool> targetPredicate,
                                           ProgressReporterCallback? progressReporter = null,
                                           int minResults = int.MaxValue,
                                           int maxDepth = int.MaxValue)
        {
            if (targetPredicate == null)
                throw new ArgumentNullException(nameof(targetPredicate), "A meaningful targetPredicate must be provided");
            ArgumentOutOfRangeException.ThrowIfNegative(maxDepth);

            // A node counts as visited as soon as it is discovered. That way each node is allocated,
            // tested and expanded once, and duplicates are dropped before any allocation happens.
            var visited = new HashSet<TNode>(_comparer) { initialNode };
            var initial = new NodeWithPredecessor(initialNode);
            var currentLevel = new List<NodeWithPredecessor> { initial };
            var results = new List<IPath<TNode>>();

            if (targetPredicate(initial))
                results.Add(new BfsPath(initial));

            var depth = 0;
            while (currentLevel.Count > 0 && depth < maxDepth)
            {
                // Second argument: nodes visited before this level, as before discovery-time marking.
                progressReporter?.Invoke(currentLevel.Count, visited.Count - currentLevel.Count);

                var nextLevel = new List<NodeWithPredecessor>();
                if (PerformParallelSearch)
                {
                    // Expand in parallel while visited is read-only, then deduplicate sequentially.
                    var candidates = currentLevel.AsParallel()
                        .SelectMany(source => _expander(source.Item)
                            .Where(dest => !visited.Contains(dest))
                            .Select(dest => (dest, source)))
                        .ToList();
                    foreach (var (dest, source) in candidates)
                        if (visited.Add(dest))
                            nextLevel.Add(new NodeWithPredecessor(dest, source));
                }
                else
                {
                    foreach (var source in currentLevel)
                    {
                        foreach (var dest in _expander(source.Item))
                            if (visited.Add(dest))
                                nextLevel.Add(new NodeWithPredecessor(dest, source));
                    }
                }

                currentLevel = nextLevel;
                depth++;

                foreach (var node in currentLevel)
                    if (targetPredicate(node))
                        results.Add(new BfsPath(node));

                if (results.Count >= minResults)
                {
                    break;
                }
            }

            return results;
        }


        /// <summary>
        ///     Returns a path to every node that has no successor outside the levels already visited.
        /// </summary>
        public IList<IPath<TNode>> FindLeafs(TNode initialNode,
                                           ProgressReporterCallback? progressReporter = null,
                                           int minResults = int.MaxValue)
        {
            // Depth at which each node was discovered. A successor counts for its source if it is new,
            // or if a sibling in the same level already discovered it (it is still in the next level).
            var discoveredAt = new Dictionary<TNode, int>(_comparer) { [initialNode] = 0 };
            var currentLevel = new List<NodeWithPredecessor> { new(initialNode) };
            var results = new List<IPath<TNode>>();

            var depth = 0;
            while (currentLevel.Count > 0)
            {
                progressReporter?.Invoke(currentLevel.Count, discoveredAt.Count - currentLevel.Count);

                var nextLevel = new List<NodeWithPredecessor>();
                foreach (var source in currentLevel)
                {
                    var hasSuccessor = false;
                    foreach (var dest in _expander(source.Item))
                    {
                        if (discoveredAt.TryAdd(dest, depth + 1))
                        {
                            nextLevel.Add(new NodeWithPredecessor(dest, source));
                            hasSuccessor = true;
                        }
                        else if (discoveredAt[dest] == depth + 1)
                            hasSuccessor = true;
                    }

                    if (!hasSuccessor)
                        results.Add(new BfsPath(source));
                }

                currentLevel = nextLevel;
                depth++;

                if (results.Count >= minResults)
                {
                    break;
                }
            }

            return results;
        }

        /// <summary>
        ///     Returns every node reachable from <paramref name="initialNode"/> (itself included), in BFS order.
        /// </summary>
        /// <param name="maxDepth">Nodes farther than this many steps from the initial node are not included.</param>
        public IReadOnlyList<TNode> FindReachable(TNode initialNode,
                                 ProgressReporterCallback? progressReporter = null,
                                 int maxDepth = int.MaxValue)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(maxDepth);

            // Only the set of nodes matters here, so no predecessor nodes are allocated.
            var visited = new HashSet<TNode>(_comparer) { initialNode };
            var reachable = new List<TNode> { initialNode };
            var levelStart = 0;

            var depth = 0;
            while (levelStart < reachable.Count && depth < maxDepth)
            {
                var levelEnd = reachable.Count;
                progressReporter?.Invoke(levelEnd - levelStart, levelStart);

                for (var i = levelStart; i < levelEnd; i++)
                {
                    foreach (var dest in _expander(reachable[i]))
                        if (visited.Add(dest))
                            reachable.Add(dest);
                }

                levelStart = levelEnd;
                depth++;
            }

            return reachable;
        }

        private class BfsPath(NodeWithPredecessor target) : IPath<TNode>
        {
            private readonly NodeWithPredecessor _target = target;
            private TNode[]? _steps;

            public TNode Target => _target.Item;
            public int Length => _target.Distance;

            /// <summary>Built on first access and cached; most callers only need <see cref="Target"/>.</summary>
            public TNode[] Steps => _steps ??= BuildSteps(_target);

            // Distance is the number of predecessors, so the path can be filled back to front directly.
            // Concurrent first accesses may both build the array; they produce equal results, so that is harmless.
            private static TNode[] BuildSteps(NodeWithPredecessor target)
            {
                var steps = new TNode[target.Distance + 1];
                for (NodeWithPredecessor? pointer = target; pointer != null; pointer = pointer.Predecessor)
                    steps[pointer.Distance] = pointer.Item;
                return steps;
            }
        }

        public class NodeWithPredecessor(TNode current, NodeWithPredecessor? predecessor = null)
        {
            public TNode Item { get; } = current;
            public NodeWithPredecessor? Predecessor { get; } = predecessor;
            public int Distance { get; set; } = (predecessor?.Distance + 1) ?? 0;

            public IEnumerable<TNode> GetHistory()
            {
                NodeWithPredecessor? pointer = this;
                do
                {
                    yield return pointer.Item;
                    pointer = pointer.Predecessor;
                } while (pointer != null);
            }
        }
    }
}