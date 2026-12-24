%% 预测模块
clear all; close all; clc;

P = [67 64 65 67 64 65 67 55 57 59 60 62 64 65    64 60 62 64 52 53 55 57 55 52 55 60 59 60];
D = [4   8 8  4   8 8  8   8   8 8  8  8  8  8     4  8  8 4  8  8   8 8   8  8  8  8  8  8];
V = [1  1  1  1  1  1  1  1   1 1  1  1  1  1     1   1  1  1  1 1   1  1  1  1  1  1  1  1];
data = [P; D; V];    % 组合成3×N矩阵       

allowed_values = unique(P);  % 提取原始P中的唯一值
allowed_durations = [4, 8];  % 允许的时值
window_size = 50;            % 保持原窗口大小
predict_steps = 45;          % 预测步数

for step = 1:predict_steps
    % 生成训练数据（三维特征窗口）
    X = []; Y = [];
    for i = 1:size(data,2)-window_size
        window = data(:, i:i+window_size-1);  % 3×50窗口
        X = [X, window(:)];                   % 展平为150×1向量
        Y = [Y, data(:, i+window_size)];       % 3×1目标值
    end
    
    % 创建网络（自动适配输入/输出维度）
    net = feedforwardnet([20, 15, 20]);  % 适度增大网络容量
    net = train(net, X, Y);
    
    % 生成预测值
    current_window = data(:, end-window_size+1:end);
    an_raw = sim(net, current_window(:));
    
    % 后处理
    an_p = allowed_values(nearest_idx(an_raw(1), allowed_values));  % 音高约束
    an_d = allowed_durations(nearest_idx(an_raw(2), allowed_durations)); % 时值约束
    an_v = max(0, min(1, an_raw(3)));   % 音量限幅
    
    % 更新数据
    data = [data, [an_p; an_d; an_v]]; 
end



%% 播放模块
bpm = 100;
fs = 44100;

% 生成音频流
full_signal = [];
for i = 1:length(P)
    note = data(1,i);              % 获取音高
    note_type = data(2,i);         % 获取时值
    volume = data(3,i);            % 获取音量
    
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

% 辅助函数：寻找最近合法值索引
function idx = nearest_idx(val, allowed)
    [~, idx] = min(abs(allowed - val));
end
