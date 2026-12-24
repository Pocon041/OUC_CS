% 创建输入和目标数据
% 输入数据: 4个样本，每个样本有2个特征
input_data = [0 0; 0 1; 1 0; 1 1]';
% 目标数据: 4个样本，每个样本有1个输出
target_data = [0; 1; 1; 0]';

% 创建神经网络
% 创建一个具有2个输入神经元、10个隐层神经元和1个输出神经元的神经网络
net = feedforwardnet(10);

% 设置训练参数
net.trainParam.epochs = 1000; % 最大训练轮次
net.trainParam.goal = 1e-5; % 训练目标误差
net.trainParam.lr = 0.1; % 学习率

% 划分数据集
% 将所有数据用于训练（不推荐，仅用于此示例）
net.divideParam.trainRatio = 1;
net.divideParam.valRatio = 0;
net.divideParam.testRatio = 0;

[trained_net, tr] = train(net, input_data, target_data);

% 测试神经网络
test_data = input_data;
test_output = trained_net(test_data);

% 将输出结果转换为二进制
binary_output = round(test_output);

% 显示结果
disp("测试数据：");
disp(test_data');
disp("测试输出：");
disp(binary_output);

% 可视化神经网络结构
view(trained_net);

% 可视化训练过程中的性能
figure;
plotperform(tr);
title('训练过程中的性能');

% 可视化训练过程中的梯度
figure;
plot(tr.gradient);
xlabel('迭代次数');
ylabel('梯度');
title('训练过程中的梯度');