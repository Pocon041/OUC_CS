%% 训练神经网络

clc ;close;clear;

midi = readmidi('kalong.mid');
notes = midiInfo(midi,0);

% 假设数据已载入到变量note中
samples = notes(:, 3:6)'; % 提取第三到第六列,并转置，生成样本合集

% 构建输入输出（当前样本预测下一个样本）
X = samples(:, 1:end-1); % 输入：前N-1个样本
Y = samples(:, 2:end);   % 输出：第N个样本

window_size = 227 ;

% 创建BP网络
net = feedforwardnet([50,35,50]); % 使用 feedforwardnet 创建网络
net.trainParam.epochs = 130;
net.trainParam.goal = 15;
net.divideFcn ='';

% 训练网络
net = train(net, X, Y);

%% 滚动预测

% 没有改变过的样本
original_samples = samples;
% 加上了预测样本后的总样本
expanded_samples = original_samples;

pred_step = 5; % 预测步数

all_pred = [];

for i = 1:pred_step
    % 得到窗口大小的预测样本
    windows_input = expanded_samples(:,end-window_size+1:end);
    % 预测下一个样本，输出的有N-1个样本
    pred = net(windows_input);
    % 给第1，2个特征取整
    pred(1,1:end) = round(pred(1,1:end));
    pred(2,1:end) = round(pred(2,1:end));
    % 得到所需要的最后一个样本
    true_pred = pred(:,end);
    % 规范预测的样本
    constrained_pred = constrain(true_pred);
    % 扩充样本集
    expanded_samples = [expanded_samples,true_pred];
    % 储存预测的样本
    all_pred = [all_pred, true_pred];

    % 重新训练神经网络
    P = expanded_samples(:, i+1:end-1);
    T = expanded_samples(:,i+2:end);
    net = adapt(net, P, T);

end


%% 将预测结果转化成midi音频

new_matrix = expanded_samples';

nsize = size(expanded_samples,2);

A = zeros(nsize, 1);  
B = repmat(2, nsize, 1); 
note_matrix = [B, A, new_matrix];
new_midi = matrix2midi(note_matrix);

writemidi(new_midi,'1.mid')

%% 对预测出来的样本规格进行限制

function constrain_pred = constrain(pred)
    persistent white_notes;
    if isempty(white_notes)
        white_notes = [];
        for midi_num = 0:127
            mod12 = mod(midi_num, 12);
            if ismember(mod12, [0,2,4,5,7,9,11])
                white_notes = [white_notes, midi_num];
            end
        end
    end
    
    pred = double(pred);
    
    for i = 1:size(pred,2)
        % 音高处理（第一列）
        original_pitch = pred(1,i);
        rounded_pitch = round(original_pitch);
        constrained_pitch = max(min(rounded_pitch, 84), 50); % 限制在50-84范围内
        [~, idx] = min(abs(white_notes - constrained_pitch));
        pred(1,i) = white_notes(idx);
        
        % 力度处理（第二列）
        pred(2,i) = max(min(pred(2,i), 100), 0);
        
        % 时值处理（第三、四列）
        if pred(3,i) <= pred(4,i)
            pred(4,i) = pred(3,i) + 0.5;
        end
        pred(4,i) = max(pred(4,i), pred(3,i) + 0.5);
    end
    constrain_pred = pred;
end