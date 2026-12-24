%% Example 1
%其目标矢量T为
T = [-1 -1 1; 1 -1 1]';
net = newhop(T);
%下面检验上述这个网络是否稳定在这些点上
Ai = T;
[Y,Pf,Af] = sim(net,2,[],Ai);
Y
Pf
Af