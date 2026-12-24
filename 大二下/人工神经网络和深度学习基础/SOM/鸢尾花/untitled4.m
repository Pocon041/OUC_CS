%load iris_dataset
%x = irisInputs;

clc;clear;close;

[attrib1, attrib2, attrib3, attrib4, class] = textread('C:\Users\czh\Desktop\人工神经网络和深度学习基础\SOM\鸢尾花\iris\iris.data', '%f%f%f%f%s', 'delimiter', ',');

x = [attrib1, attrib2, attrib3, attrib4];

%x = minmax(x);
%x = softmax(x);

x = x';

% 创建SOM网
dimension1 = 5;
dimension2 = 5;
net = selforgmap([dimension1 dimension2],2000,3, 'hextop', 'linkdist');




% 训练网络
[net,tr] = train(net,x);

% 测试网络
y = net(x);

% 查看网络结构
view(net)

% 绘图
figure, plotsomtop(net)
figure, plotsomnc(net)
figure, plotsomnd(net)
figure, plotsomplanes(net)
figure, plotsomhits(net,x)
figure, plotsompos(net,x)

