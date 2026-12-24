clc;clear;close;

[attrib1, attrib2, attrib3, attrib4, class] = textread('C:\Users\czh\Desktop\人工神经网络和深度学习基础\SOM\iris\iris.data', '%f%f%f%f%s', 'delimiter', ',');

x = [attrib1, attrib2, attrib3, attrib4];

net = selforgmap([8 8]);
%view(net)

[net,tr] = train(net,x);

y = net(x);
cluster_index = vec2ind(y);

plotsomtop(net)

plotsomhits(net,x)

plotsomnc(net)

plotsomnd(net)

plotsomplanes(net)