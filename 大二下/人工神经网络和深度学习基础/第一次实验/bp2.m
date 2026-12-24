clear all; close all; clc;

%% 自定义数据集构造（关键修改部分）
% 输入数据P：3行N列的矩阵，每个列向量代表一个样本
% 目标数据T：1行N列的矩阵，每个元素对应P的预测目标
P = [1  2  3  4  5;    % 特征维度1
     10 20 30 40 50;    % 特征维度2 
     5  6  7  8  9];    % 特征维度3
T = [15, 25, 35, 45, 55]; % 每个样本对应的目标值

%% 数据预处理（保持不变）
[Pn, inputPS] = mapminmax(P);
[Tn, outputPS] = mapminmax(T);

%% 网络配置（可根据需求调整）
net = feedforwardnet([7,5], 'trainrp');
net.inputs{1}.processFcns = {'mapminmax'};
net.outputs{2}.processFcns = {'mapminmax'};

%% 训练与验证
[net,tr] = train(net,Pn,Tn);

%% 新样本预测（示例）
P_new = [2  6;   % 新样本特征1
        22 66;   % 新样本特征2
        7  8];   % 新样本特征3
Pn_new = mapminmax('apply', P_new, inputPS);
Y_pred = mapminmax('reverse', net(Pn_new), outputPS);

disp('预测结果：');
disp(round(Y_pred));
