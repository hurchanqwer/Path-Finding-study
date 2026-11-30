using UnityEngine;
using System.Collections.Generic;
using System;
using System.Collections;

// 길찾기 단계별로 노드 구성을 바꾸기 위해 namespace를 따로 구성했습니다.
namespace DFSBFS
{
    public class Node
    {
        public float size = 0.4f;
        public int x, y;
        public bool visited = false;
        List<Node> neighbors = new List<Node>();
    }

    // BFS와 DFS를 구현한 예제입니다.
    public class FirstPathfinding : MonoBehaviour
    {
        Node[,] Graph = new Node[10, 10];
        Node startNode = null;

        int[] dx = { 1, 0, -1, 0 };
        int[] dy = { 0, -1, 0, 1 };
        public enum SearchType
        {
            BFS,
            DFS
        }
        public SearchType currentSearchType = SearchType.BFS;

        //맵 초기화
        void Start()
        {
            for (int i = 0; i < Graph.GetLength(0); i++)
            {
                for (int j = 0; j < Graph.GetLength(1); j++)
                {
                    Graph[i, j] = new Node
                    {
                        x = i,
                        y = j
                    };
                }
            }
        }

        //마우스 포지션으로 인덱스 설정(노드 선택)
        public void Point2Index(Vector2 point)
        {


            Vector2Int index = new Vector2Int
            {
                x = Math.Clamp((int)Math.Round(point.x), 0, Graph.GetLength(0) - 1),
                y = Math.Clamp((int)Math.Round(point.y), 0, Graph.GetLength(1) - 1)
            };


            startNode = Graph[index.x, index.y];
        }

        //탐색 시작
        public void Scan()
        {
            if (startNode == null) return;
            StopAllCoroutines();
            graphReset();
            if (currentSearchType == SearchType.BFS)
            {
                StartCoroutine(BFS(startNode));
            }
            else
            {
                StartCoroutine(DFS(startNode));
            }
        }

        private void graphReset()
        {
            foreach (var node in Graph)
            {
                node.visited = false;
            }
        }

        /// <summary>
        /// 너비 우선 탐색(BFS) 구현
        /// 후보 등록 시 방문처리
        /// </summary>

        IEnumerator BFS(Node start)
        {
            Queue<Node> q = new Queue<Node>();
            start.visited = true;
            q.Enqueue(start);

            while (q.Count > 0)
            {
                Node current = q.Dequeue();
                yield return new WaitForSeconds(0.1f);
                for (int i = 0; i < 4; i++)
                {

                    int newX = current.x + dx[i];
                    int newY = current.y + dy[i];

                    if (newX >= 0 && newX < Graph.GetLength(0) && newY >= 0 && newY < Graph.GetLength(1))
                    {
                        Node neighbor = Graph[newX, newY];
                        if (!neighbor.visited)
                        {
                            neighbor.visited = true;
                            q.Enqueue(neighbor);

                        }
                    }
                }
            }
            yield break;
        }
        // 로직이 옳다 생각했으나, 중복 삽입 문제가 있었따.

        // IEnumerator DFS(Node start)
        // {
        //     Stack<Node> s = new Stack<Node>();

        //     s.Push(start);

        //     while (s.Count > 0)
        //     {
        //         Node current = s.Pop();
        //         if (current.visited) continue;
        //         current.visited = true;
        //         yield return new WaitForSeconds(0.1f);
        //         for (int i = 0; i < 4; i++)
        //         {

        //             int newX = current.x + dx[i];
        //             int newY = current.y + dy[i];

        //             if (newX >= 0 && newX < Graph.GetLength(0) && newY >= 0 && newY < Graph.GetLength(1))
        //             {
        //                 Node neighbor = Graph[newX, newY];
        //                 if (!neighbor.visited && !s.Contains(neighbor))
        //                 {

        //                     s.Push(neighbor);
        //                 }
        //             }
        //         }
        //     }
        //     yield break;
        // }
        /// <summary>
        /// 깊이 우선 탐색(DFS) 구현 
        /// 재귀함수는 스택을 사용하지 않고, 함수 호출 스택을 이용하여 깊이 우선 탐색을 수행합니다.
        /// 위의 코드는 중복 삽입의 문제가 있었다.
        /// 스택 선언 x, bfs와 달리 방문시에 visited를 true
        /// </summary>

        IEnumerator DFS(Node current)
        {
            if (current.visited)
                yield break;

            current.visited = true;

            yield return new WaitForSeconds(0.1f);

            for (int i = 0; i < 4; i++)
            {
                int newX = current.x + dx[i];
                int newY = current.y + dy[i];

                if (newX >= 0 && newX < Graph.GetLength(0) &&
                    newY >= 0 && newY < Graph.GetLength(1))
                {
                    Node neighbor = Graph[newX, newY];

                    if (!neighbor.visited)
                    {
                        yield return DFS(neighbor);
                    }
                }
            }
        }
        void Update()
        {
            if (Input.GetMouseButtonDown(0))
            {
                // 마우스의 화면 좌표를 복사한 뒤, Z값(카메라와의 거리)을 강제로 지정합니다.
                Vector3 mouseScreenPos = Input.mousePosition;

                // 메인 카메라는 Z = -10에 위치하므로 절대값을 취해 거리 10을 줍니다.
                mouseScreenPos.z = Mathf.Abs(Camera.main.transform.position.z);

                // 거리가 보정된 화면 좌표를 우측 월드 좌표로 변환합니다.
                Vector2 mouseWorldPos = Camera.main.ScreenToWorldPoint(mouseScreenPos);

                Point2Index(mouseWorldPos);
                Scan();
            }
        }

        void OnDrawGizmos()
        {
            if (Graph == null || !Application.isPlaying) return;
            foreach (var node in Graph)
            {
                Gizmos.color = node.visited ? Color.green : Color.red;
                Gizmos.DrawCube(new Vector3(node.x, node.y, 0), new Vector3(node.size, node.size, 0));
            }
        }
    }
}