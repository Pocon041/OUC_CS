clear all;                      %清除所有变量
close all;                      %清图
clc;  
% 生成三维滑动窗口数据
P = [];
T = [];
for k = 1:17
    P = [P, [k; k+1; k+2]];
    T = [T, k+3]; 
end

% 数据归一化
[Pn, inputPS] = mapminmax(P);
[Tn, outputPS] = mapminmax(T);

% 创建网络
net = feedforwardnet([7,5], 'trainrp');

net.inputs{1}.processFcns = {'mapminmax'};
net.outputs{2}.processFcns = {'mapminmax'};

% 训练网络
[net,tr] = train(net,Pn,Tn);

% 新数据预测（需构造三维输入）
P_new = [4:22; 5:23; 6:24];  % 输入维度必须匹配训练数据
Pn_new = mapminmax('apply', P_new, inputPS);
Y_pred = mapminmax('reverse', net(Pn_new), outputPS);

t_sim = sim(net,P_new);

disp(round(Y_pred))  % 应输出6-25的整数序列
