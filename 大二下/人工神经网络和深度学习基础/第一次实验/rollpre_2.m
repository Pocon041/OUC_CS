%% 数据准备
data = [2.1 3.5 5.2 6.8 8.0 9.5 11.1 12.7 14.3 15.9]; % 示例数据
window_size = 5;      % 滑动窗口大小
data_normalized = (data - min(data)) / (max(data) - min(data)); % 归一化到[0,1]

%% 创建滑动窗口数据集
X = []; Y = [];
for i = 1:length(data_normalized)-window_size
    X = [X; data_normalized(i:i+window_size-1)];
    Y = [Y; data_normalized(i+window_size)];
end

%% 划分训练集和测试集（8:2）
split_point = floor(0.8*size(X,1));
X_train = X(1:split_point,:)';
Y_train = Y(1:split_point,:)';
X_test = X(split_point+1:end,:)';
Y_test = Y(split_point+1:end,:)';

%% 创建BP神经网络
net = feedforwardnet([10 5]);  % 双隐藏层（10和5个神经元）
net.trainFcn = 'trainlm';      % Levenberg-Marquardt算法
net.trainParam.epochs = 1000;  % 最大训练次数
net.trainParam.goal = 1e-5;    % 训练目标误差

%% 训练网络
[net, tr] = train(net, X_train, Y_train);

%% 测试网络性能
Y_pred = net(X_test);
mse = mean((Y_test - Y_pred).^2);
fprintf('测试集MSE: %.4f\n', mse);

%% 滚动预测（预测下一个值）
last_window = data_normalized(end-window_size+1:end); % 取最后三个数据
predicted_normalized = net(last_window');
predicted_value = predicted_normalized*(max(data)-min(data)) + min(data);

%% 结果可视化
figure
plot(1:length(Y_test), Y_test*(max(data)-min(data)) + min(data), 'b-o')
hold on
plot(1:length(Y_pred), Y_pred*(max(data)-min(data)) + min(data), 'r--*')
legend('实际值','预测值')
title('测试集预测效果对比')
xlabel('时间步')
ylabel('数值')