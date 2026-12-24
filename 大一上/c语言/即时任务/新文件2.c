#include <stdio.h>
#include <string.h>
#include <ctype.h>

int main(){
    int T, n, place = 0;
    char left[] = "LEFT";
    char right[] = "RIGHT";
    scanf("%d",&T);
    getchar(); // Consume newline from previous input
    
    int i, j, k;
    int daystep[50][2]; // 增加一个数组来存储每天每步的步数和方向
    for (i = 0; i < T; i++){
        scanf("%d", &n);
        for (j = 0; j < n; j++){
            char step[20];
            scanf("%s", step);
            
            if (strcmp(step, left) == 0){
                place--;
                daystep[j][0] = -1; // 存储这一步的方向为左
            }
            else if (strcmp(step, right) == 0){
                place++;
                daystep[j][0] = 1; // 存储这一步的方向为右
            }
            else{
                int sameAs = 0;
                for(k = 0; isdigit(step[k]); k++){
                    sameAs = sameAs * 10 + step[k] - '0';
                }
                // 检查她走的这一步是否与之前的某一步相同，并相应地更新位置
                for (int l = 0; l < j; l++){
                    if (daystep[l][1] == sameAs){ // 如果找到了相同的步数
                        place += daystep[l][0]; // 按照之前相同步数所在的方向更新位置
                        break;
                    }
                }
                daystep[j][1] = sameAs; // 存储这一步的步数
            }
        }
        printf("%d\n",place);
    }
    
    return 0;
}
