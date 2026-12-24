clc;clear;close;

[attrib1, attrib2, attrib3, attrib4,attrib5,attrib6,attrib7,attrib8,attrib9,attrib10,attrib11,quality] = textread('C:\Users\czh\Desktop\人工神经网络和深度学习基础\SOM\wine\wine+quality\winequality-red.csv', '%f%f%f%f%f%f%f%f%f%f%f%f', 'delimiter', ';');

x = [attrib1, attrib2, attrib3, attrib4,attrib5,attrib6,attrib7,attrib8,attrib9,attrib10,attrib11,quality];

x = x(:, 1:11);  % 确认只使用属性，quality列可能需要排除
% 对数据归一化
x = (x - min(x)) ./ (max(x) - min(x));

x = x';

dimension1 = 4;
dimension2 = 4;
net = selforgmap([dimension1 dimension2], 1000,3, 'hextop', 'linkdist');

[net,tr] = train(net,x);

y = net(x);