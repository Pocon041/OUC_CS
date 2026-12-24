%% 训练神经网络
clc ;close;clear;

midi = readmidi('kalong.mid');
notes = midiInfo(midi,0);

% 假设数据已载入到变量note中
samples = notes(:, 3:6)'; % 提取第三到第六列,并转置，生成样本合集

% 构建输入输出（当前样本预测下一个样本）
X = samples(:, 1:end-1); % 输入：前N-1个样本
Y = samples(:, 2:end);   % 输出：第N个样本

window_size = 227;

% 创建BP网络
net = feedforwardnet([50,35,50]); % 使用 feedforwardnet 创建网络
net.trainParam.epochs = 20000;
net.trainParam.goal = 1e-6;

% 训练网络
net = train(net, X, Y);
%% 预测单个样本

% 使用最后一个输入样本的前N-1个特征进行预测  
%last_input = samples(:, end);  % 获取最后一个样本的个特征
windows_input = samples(:,end-window_size+1:end);

% 维度调整（将窗口数据展平为4*window_size×1向量）
flattened_input = windows_input(:);

% 预测下一个样本
pred = net(windows_input);
pred(1,1:end) = round(pred(1,1:end));
pred(2,1:end) = round(pred(2,1:end));
true_pred = pred(:,end);
disp('预测的下一个样本：');  
constrained_pred = constrain(pred);
disp(constrained_pred);  

% 储存预测结果
new_matrix = [];
new_matrix = [new_matrix,pred'];

A = zeros(window_size, 1);  
B = repmat(2, window_size, 1); 
note_matrix = [B, A, new_matrix];

new_midi = matrix2midi(note_matrix);

writemidi(new_midi,'exp.mid')



function constrain_pred = constrain(pred)
    pred = double(pred);

    for i = 1:size(pred,2)
        if pred(3,i)<=pred(4,i)
            pred(4,i) = pred(3,i)+0.5;
            pred(4,i) = max(pred(4,i), pred(3,i) + 0.5);
        end
    end
    % assert(all(pred(4,:) > pred(3,:)), '约束未完全生效');
    constrain_pred = pred;
end



