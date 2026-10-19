#include <bits/stdc++.h>
using namespace std;


class Graph
{
private:
    int node;
    int edge;
    //vector<vector<int>> adjMatrix;
    vector<vector<int>> adjList;

public:
    //Graph(int n, int e): node(n), edge(e), adjMatrix(n + 1, vector<int>(n + 1, 0)){}
    Graph(int n, int e): node(n), edge(e), adjList(n + 1){}

    void addEdge(int u, int v){
        //adjMatrix[u][v] = 1;
        //adjMatrix[v][u] = 1;
        adjList[u].push_back(v);
        adjList[v].push_back(u);
    }

    void bfs(int source){
        vector<bool> visited(node, false);
        queue<int> q;

        q.push(source);
        visited[source] = true;

        while(!q.empty()){
            int curr = q.front();
            q.pop();
            cout << curr << " ";

            // for(int i = 1; i <= node; i++){
            //     //if(adjMatrix[curr][i] == 1 && !visited[i]){
            //     if(adjList[curr][i] == 1 && !visited[i]){
            //         visited[i] = true;
            //         q.push(i);
            //     }
            // }
            for(int neighbor: adjList[curr]){
                if(!visited[neighbor]){
                    visited[neighbor] = true;
                    q.push(neighbor);
                }
            }
        }
        cout << "\n";
    }

};

int main(){
    ios::sync_with_stdio(0);
    cin.tie(0);

    int node, edge; cin >> node >> edge;
    Graph g(node, edge);

    for(int i = 0; i < edge; i++){
        int u, v; 
        cin >> u >> v;
        g.addEdge(u, v);
    }

    int source; cin >> source;

    g.bfs(source);

    return 0;
}