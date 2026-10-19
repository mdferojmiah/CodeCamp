#include <bits/stdc++.h>
using namespace std;

class Graph{
private:
    int node;
    int edge;
    vector<vector<int>> adjList;


    void dfs_util(int source, vector<bool> &visited){
        visited[source] = true;
        cout << source <<  " ";

        for(int neibhour: adjList[source]){
            if(!visited[neibhour]){
                dfs_util(neibhour, visited);
            }
        }
    }

public:
    Graph(int n, int e): node(n), edge(e), adjList(n + 1){}

    void addEdge(int u, int v){
        adjList[u].push_back(v);
        adjList[v].push_back(u);
    }

    void dfs(int source){
        vector<bool> visited(node + 1, false);

        dfs_util(source, visited);
        cout << endl;
    }

    void display(){
        for(int i = 1; i <= node; i++){
            for(int x: adjList[i]){
                cout << x << " ";
            }
            cout << endl;
        }
    }
};

int main(){
    ios::sync_with_stdio(0);
    cin.tie(0);

    int node, edge; cin >> node >> edge;

    Graph g(node, edge);
    for (int i = 0; i < edge; i++)
    {
        int u, v; cin >> u >> v;
        g.addEdge(u, v);
    }
    
    //g.display();

    int source; cin >> source;
    g.dfs(source);

    return 0;
}