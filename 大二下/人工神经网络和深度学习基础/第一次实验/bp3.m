%% 此程序为基于BP神经网络的数字序列预测
clear; close all; clc;

%% 第一步 准备序列数据（示例数据，可替换为实际序列）
% 示例：使用正弦波+噪声的序列（长度200）
t = 0:0.1:20;
original_seq = sin(t) + 0.2*randn(size(t)); % 原始序列
seq_length = length(original_seq);

%% 第二步 创建滑动窗口数据（用前5个预测第6个）
window_size = 5;  % 窗口大小可调
X = []; Y = [];
for i = 1:seq_length - window_size
    X = [X; original_seq(i:i+window_size-1)]; % 输入窗口
    Y = [Y; original_seq(i+window_size)];     % 输出值
end

%% 第三步 划分训练集/测试集（按时间顺序）
train_ratio = 0.9;
split_idx = floor(size(X,1)*train_ratio);

input_train = X(1:split_idx, :)';
output_train = Y(1:split_idx, :)';
input_test = X(split_idx+1:end, :)';
output_test = Y(split_idx+1:end, :)';

%% 第四步 数据归一化
[inputn, inputps] = mapminmax(input_train, -1, 1);
[outputn, outputps] = mapminmax(output_train, -1, 1);

%% 第五步 构建BP网络
hiddennum = 8;  % 隐层节点数可调
net = newff(inputn, outputn, hiddennum, {'tansig','purelin'}, 'trainlm');

%% 第六步 网络参数配置
net.trainParam.epochs = 1000;
net.trainParam.lr = 0.005;       % 减小学习率
net.trainParam.goal = 1e-5;

%% 第七步 训练网络
net = train(net, inputn, outputn);

%% 第八步 测试预测
inputn_test = mapminmax('apply', input_test, inputps);
an = sim(net, inputn_test);
test_simu = mapminmax('reverse', an, outputps);

%% 第九步 可视化对比
figure('Position',[100,100,800,400])
subplot(2,1,1)
plot(output_test, 'bo-', 'LineWidth', 1.5)
hold on; plot(test_simu, 'r*-', 'LineWidth', 1.5)
legend('实际值','预测值')
title('测试集预测效果'); xlabel('时间步'); ylabel('数值')

subplot(2,1,2)
stem(abs(test_simu - output_test), 'filled')
title('预测误差分布'); xlabel('时间步'); ylabel('绝对误差')

%% 第十步 实时预测（核心功能）
while true
    user_input = input('请输入历史序列（空格分隔，至少5个数字）: ', 's');
    last_nums = str2num(user_input);
    
    if length(last_nums) < window_size
        disp(['需要至少' num2str(window_size) '个历史数据！']);
        continue;
    end
    
    % 取最后window_size个数据
    input_seq = last_nums(end-window_size+1:end)';
    
    % 归一化处理
    inputn_seq = mapminmax('apply', input_seq, inputps);
    
    % 神经网络预测
    pred = sim(net, inputn_seq);
    
    % 反归一化
    next_num = mapminmax('reverse', pred, outputps);
    
    disp(['预测的下一个数字为: ' num2str(next_num)]);
    disp('-----------------------------------');
end
