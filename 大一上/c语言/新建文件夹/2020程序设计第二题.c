#include<stdio.h>
#include<math.h>

struct dot{
    int x;
    int y;
};

double len(struct dot star1, struct dot star2){
    return(sqrt((star1.x - star2.x) * (star1.x - star2.x) + (star1.y - star2.y) * (star1.y - star2.y)));
}

int main(){
    int n, i, j;
    scanf("%d", &n);
    struct dot star[n], temp;
    double sum = 0; // 初始化sum
    struct dot *p1, *p2;
    
    for(i = 0; i < n; i++){
        scanf("%d %d", &star[i].x, &star[i].y);
    }
    
    // 对点进行排序
    for(i = 0; i < n - 1; i++){
        for(j = i + 1; j < n; j++){
            p1 = &star[i];
            p2 = &star[j];
            if(p2->x < p1->x || (p2->x == p1->x && p2->y < p1->y)){
                temp = *p1;
                *p1 = *p2;
                *p2 = temp;
            }
        }
    }
    
    // 计算相邻点之间的距离之和
    for(i = 1; i < n; i++){
        sum += len(star[i], star[i - 1]);
    }
    
    printf("%.3lf", sum);
    return 0; // 添加返回语句
}
