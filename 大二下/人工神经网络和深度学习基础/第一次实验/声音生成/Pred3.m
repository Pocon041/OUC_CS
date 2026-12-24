%% 预测模块
clear all; close all; clc;

P = [67 64 65 67 64 65 67 55 57 59 60 62 64 65    64 60 62 64 52 53 55 57 55 52 55 60 59 60  57 60 59 57 55 53 55 53 52 53 55 57 59 60 57 60 59 60 59 60 59 55 57 59 60 62 64 65   67 64];
D = [4   8 8  4   8 8  8   8   8 8  8  8  8  8     4  8  8 4  8  8   8 8   8  8  8  8  8  8];
V = [1  1  1  1  1  1  1  1   1 1  1  1  1  1     1   1  1  1  1 1   1  1  1  1  1  1  1  1];


allowed_values = unique(P);  % 提取原始P中的唯一值
window_size = 50;

predict_steps = 45; 
for step = 1:predict_steps
    % --- 生成训练数据 ---
    X = [];
    Y = [];
    for i = 1:length(P) - window_size
        X(:, i) = P(i:i + window_size - 1); 
        Y(:, i) = P(i + window_size);       
    end
    
    % --- 创建并训练网络 ---
    net = feedforwardnet([15,12,15]);
    net.trainParam.epochs = 200;
    net = train(net, X, Y); 
    
    % --- 预测下一个点（限制在allowed_values中）---
    current_input = P(end - window_size + 1 : end)'; 
    an_raw = sim(net, current_input);       % 原始预测值（浮点数）
    [~, idx] = min(abs(allowed_values - an_raw));  % 找最接近的合法值
    an = allowed_values(idx);               
    
    % --- 更新数据序列 ---
    P = [P, an];
end

disp('最终更新后的 P:');
disp(P);

%% 播放模块
bpm = 100;
fs = 44100;

% 生成音频流
full_signal = [];
for i = 1:length(P)
    note = P(1,i);               % 音高 
    note_type = 16 ;       % 时值分母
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