using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Runtime.InteropServices;

namespace Core
{
    public class DijkstraSearch<TNode> where TNode : notnull
    {
        public delegate void ProgressReporterCallback(int workingSetCount, int visitedCount);

        private readonly IEqualityComparer<TNode> _comparer;
        private readonly Func<TNode, IEnumerable<(TNode node, float cost)>> _expander;

        /// <summary>
        ///     Prepares a Dijkstra search.
        /// </summary>
        /// <param name="expander">Callback to get the possible nodes from a source node</param>
        public DijkstraSearch(IEqualityComparer<TNode>? comparer,
                              Func<TNode, IEnumerable<(TNode node, float cost)>> expander)
        {
            _comparer = comparer ?? EqualityComparer<TNode>.Default;
            _expander = expander;
        }

        public DijkstraPath? FindFirst(TNode initialNode,
                                      Func<TNode, bool> targetPredicate,
                                      ProgressReporterCallback? progressReporter = null)
        {
            var result = FindAll(initialNode, targetPredicate, progressReporter, 1);
            return result.FirstOrDefault();
        }

        public IList<DijkstraPath> FindAll(TNode initialNode,
                                               Func<TNode, bool> targetPredicate,
                                               ProgressReporterCallback? progressReporter =
                                                   null,
                                               int minResults = int.MaxValue)
        {
            // Per node: the cheapest cost queued so far, and whether the node is finished
            var states = new Dictionary<TNode, NodeState>(_comparer);
            // Costs are never updated in the queue. A cheaper path adds a second entry,
            // and the outdated one is skipped when it is dequeued.
            var nodeQueue = new PriorityQueue<DijkstraNode, float>();
            var visitedCount = 0;

            var origin = new DijkstraNode(initialNode);
            nodeQueue.Enqueue(origin, origin.Cost);

            var results = new List<DijkstraPath>();

            while (nodeQueue.Count > 0)
            {
                progressReporter?.Invoke(nodeQueue.Count, visitedCount);

                DijkstraNode nextNode;
                do
                {
                    if (!nodeQueue.TryDequeue(out nextNode!, out _))
                    {
                        return results;
                    }
                } while (!TryVisit(nextNode.Item));

                if (targetPredicate(nextNode.Item))
                {
                    results.Add(new DijkstraPath(nextNode));
                    if (results.Count >= minResults)
                    {
                        break;
                    }
                }

                foreach (var (node, edgeCost) in _expander(nextNode.Item))
                {
                    EnqueueIfCheaper(node, nextNode, edgeCost);
                }
            }

            return results;

            bool TryVisit(TNode node)
            {
                ref var state = ref CollectionsMarshal.GetValueRefOrAddDefault(states, node, out _);
                if (state.IsVisited)
                {
                    return false;
                }

                state.IsVisited = true;
                visitedCount++;
                return true;
            }

            void EnqueueIfCheaper(TNode node, DijkstraNode predecessor, float edgeCost)
            {
                var cost = predecessor.Cost + edgeCost;
                ref var state = ref CollectionsMarshal.GetValueRefOrAddDefault(states, node, out var isKnown);
                if (isKnown && (state.IsVisited || cost >= state.BestCost))
                {
                    return;
                }

                state.BestCost = cost;
                nodeQueue.Enqueue(new DijkstraNode(node, predecessor, cost), cost);
            }
        }

        private struct NodeState
        {
            public float BestCost;
            public bool IsVisited;
        }

        public class DijkstraPath : IPath<TNode>
        {
            public DijkstraPath(TNode singleNode)
            {
                Target = singleNode;
                Length = 0;
                Steps = new[] { singleNode };
            }

            public DijkstraPath(DijkstraNode target)
            {
                Contract.Assert(target != null);
                Target = target.Item;
                Steps = target.GetHistory().Reverse().ToArray();
                Length = Steps.Length - 1;
                Cost = target.Cost;
            }

            public TNode Target { get; }
            public int Length { get; }
            public TNode[] Steps { get; }
            public float Cost { get; set; }
        }

        public class DijkstraNode
        {
            internal DijkstraNode(TNode item)
            {
                Item = item;
                Predecessor = null;
                Cost = 0f;
            }

            internal DijkstraNode(TNode item, DijkstraNode predecessor, float cost)
            {
                Item = item;
                Predecessor = predecessor;
                Cost = cost;
            }

            public float Cost { get; }
            public TNode Item { get; }
            private DijkstraNode? Predecessor { get; }

            public IEnumerable<TNode> GetHistory()
            {
                var pointer = this;
                do
                {
                    yield return pointer.Item;
                    pointer = pointer.Predecessor;
                } while (pointer != null);
            }
        }
    }
}