//*****************************************************************************
//** 417. Pacific Atlantic Water Flow                               leetcode **
//*****************************************************************************
//** Water climbs the mountain’s crest,                                      **
//** To oceans east and west it’s pressed.                                   **
//** Mark each path the rivers trace,                                        **
//** Both seas are reached to find their place.                              **
//*****************************************************************************

typedef struct {
    int x;
    int y;
} Pair;

typedef struct {
    Pair* data;
    int front;
    int back;
    int size;
    int capacity;
} Queue;

Queue* createQueue(int capacity)
{
    Queue* q = (Queue*)malloc(sizeof(Queue));
    q->data = (Pair*)malloc(sizeof(Pair) * capacity);
    q->front = 0;
    q->back = 0;
    q->size = 0;
    q->capacity = capacity;
    return q;
}

bool isEmpty(Queue* q)
{
    return q->size == 0;
}

void enqueue(Queue* q, int x, int y)
{
    q->data[q->back].x = x;
    q->data[q->back].y = y;
    q->back = (q->back + 1) % q->capacity;
    q->size++;
}

Pair dequeue(Queue* q)
{
    Pair val = q->data[q->front];
    q->front = (q->front + 1) % q->capacity;
    q->size--;
    return val;
}

void freeQueue(Queue* q)
{
    free(q->data);
    free(q);
}

int DIRS[4][2] = {{0,1},{1,0},{0,-1},{-1,0}};

void bfs(int** heights, int m, int n, Queue* q, bool** seen)
{
    while (!isEmpty(q))
    {
        Pair p = dequeue(q);
        int i = p.x;
        int j = p.y;
        int h = heights[i][j];
        for (int d = 0; d < 4; d++)
        {
            int x = i + DIRS[d][0];
            int y = j + DIRS[d][1];
            if (x < 0 || x >= m || y < 0 || y >= n)
                continue;
            if (seen[x][y] || heights[x][y] < h)
                continue;
            enqueue(q, x, y);
            seen[x][y] = true;
        }
    }
}

/**
 * Return an array of arrays of size *returnSize.
 * The sizes of the arrays are returned as *returnColumnSizes array.
 * Note: Both returned array and *returnColumnSizes array must be malloced, assume caller calls free().
 */
int** pacificAtlantic(int** heights, int heightsSize, int* heightsColSize, int* returnSize, int** returnColumnSizes)
{
    int m = heightsSize;
    int n = heightsColSize[0];
    *returnSize = 0;
    int** ans = (int**)malloc(sizeof(int*) * m * n);
    *returnColumnSizes = (int*)malloc(sizeof(int) * m * n);

    bool** seenP = (bool**)malloc(sizeof(bool*) * m);
    bool** seenA = (bool**)malloc(sizeof(bool*) * m);
    for (int i = 0; i < m; i++)
    {
        seenP[i] = (bool*)calloc(n, sizeof(bool));
        seenA[i] = (bool*)calloc(n, sizeof(bool));
    }

    Queue* qP = createQueue(m * n);
    Queue* qA = createQueue(m * n);

    for (int i = 0; i < m; i++)
    {
        enqueue(qP, i, 0);
        enqueue(qA, i, n - 1);
        seenP[i][0] = true;
        seenA[i][n - 1] = true;
    }

    for (int j = 0; j < n; j++)
    {
        enqueue(qP, 0, j);
        enqueue(qA, m - 1, j);
        seenP[0][j] = true;
        seenA[m - 1][j] = true;
    }

    bfs(heights, m, n, qP, seenP);
    bfs(heights, m, n, qA, seenA);

    for (int i = 0; i < m; i++)
    {
        for (int j = 0; j < n; j++)
        {
            if (seenP[i][j] && seenA[i][j])
            {
                ans[*returnSize] = (int*)malloc(sizeof(int) * 2);
                ans[*returnSize][0] = i;
                ans[*returnSize][1] = j;
                (*returnColumnSizes)[*returnSize] = 2;
                (*returnSize)++;
            }
        }
    }

    freeQueue(qP);
    freeQueue(qA);
    for (int i = 0; i < m; i++)
    {
        free(seenP[i]);
        free(seenA[i]);
    }
    free(seenP);
    free(seenA);

    return ans;
}
