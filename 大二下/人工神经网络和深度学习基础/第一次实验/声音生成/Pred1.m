%% 预测模块
clear all; close all; clc;

P = [67 64 65 67 64 65 67 55 57 59 60 62 64 65    64 60 62 64 52 53 55 57 55 52 55 60 59 60  57 60 59 57 55 53 55 53 52 53 55 57 59 60 57 60 59 60 59 60 59 55 57 59 60 62 64 65];
%T = [64 65 66 67 68 69 70 71];

window_size = 52;
X = []; 
Y = [];

for i = 1:length(P) - window_size
    X(:, i) = P(i:i + window_size - 1); % 提取窗口大小的元素
    Y(:, i) = P(i + window_size); 
end

% 创建神经网络
net = feedforwardnet([10]); % 使用 feedforwardnet 创建网络
net.trainParam.epochs = 20000;
net.trainParam.goal = 0;

% 训练网络
net = train(net, X, Y);

% 进行滚动预测
current_input = P(end - window_size + 1 : end)'; % 初始化输入为最后的窗口
predictions = []; % 存储预测结果

% 进行预测
for i = 1:40
    an = round(sim(net,current_input));
    predictions = [predictions;an];
    current_input = [current_input(2:end); an];
end

% 填充到样本中
predictions_row = predictions'; 
P = [P, predictions_row];
disp('更新后的 P:');
disp(P);




%% 播放模块
bpm = 200;
fs = 44100;

% 生成音频流
full_signal = [];
for i = 1:length(P)
    note = P(1,i);               % 音高
    note_type = 8 ;       % 时值分母
    volume = 1;           % 音量
    
    % 计算音符实际时长
    duration = (60/bpm) * (4/note_type);  
    
    % 生成音频信号
    wave = key(note, duration, volume, fs);  
    full_signal = [full_signal, wave];
end

sound(full_signal, fs);

% 产生单个音
function output = key(p, duration, volume, fs)
    t = 0 : 1/fs : duration;  % 时间轴
    freq = 440 * 2^((p-69)/12);  % MIDI编号转频率
    wave = sin(2*pi*freq*t);     % 生成正弦波
    
    % 音量控制（限制范围防止削波）
    volume = max(0, min(1, volume));  % 限制在 0~1 之间
    output = wave * volume;           % 应用音量
    
    % 添加10ms淡入淡出防止爆音
    fade_len = round(0.01*fs);
    fade_in = linspace(0,1,fade_len);
    fade_out = linspace(1,0,fade_len);
    output(1:fade_len) = output(1:fade_len) .* fade_in;
    output(end-fade_len+1:end) = output(end-fade_len+1:end) .* fade_out;
end









