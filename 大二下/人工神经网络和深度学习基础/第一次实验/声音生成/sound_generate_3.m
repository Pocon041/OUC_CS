%% 基础设置
clc; clear;
fs = 44100;     % 采样率
bpm = 100;      % 速度
max_notes = 3;  % 每个片段最大音符数 (可修改)

%% 定义音符序列 (自动填充NaN对齐列)
% 格式: [时值分母, 音符1_MIDI, 音量, 音符2_MIDI, 音量,... ]
track = [
   4,  60,0.8,  NaN,NaN,   NaN,NaN;   % 单音C4
   8,  60,0.5,  64,0.7,   67,0.3;     % C大三和弦
   2,  72,1.0,  NaN,NaN,   NaN,NaN;   % 单音C5
   4,  65,0.6,  69,0.4,   72,0.3      % F大三和弦
];

%% 预计算总时长
total_duration = sum(60/bpm * 4./track(:,1));
fprintf('总时长: %.2f秒\n', total_duration);

%% 预分配内存
total_samples = sum(round( (60/bpm)*(4./track(:,1)) * fs ));
full_signal = zeros(1, total_samples);
ptr = 1; % 音频指针

%% 主合成循环
for i = 1:size(track,1)
    % 解析参数
    note_type = track(i,1);
    notes = track(i,2:end);
    
    % 计算片段参数
    duration = (60/bpm) * (4/note_type);
    samples = round(duration * fs);
    
    % 生成片段音频
    fragment = zeros(1, samples);
    for j = 1:2:length(notes)
        midi_p = notes(j);
        vol = notes(j+1);
        
        if isnan(midi_p) || isnan(vol)
            continue; % 跳过填充的NaN
        end
        
        % 生成单音波形
        wave = key(midi_p, duration, vol, fs);
        wave = [wave, zeros(1, samples - length(wave))]; % 对齐时长
        
        fragment = fragment + wave;
    end
    
    % 动态限幅处理
    peak = max(abs(fragment));
    if peak > 1
        fragment = fragment / peak;
    end
    
    % 存储到总信号
    full_signal(ptr:ptr+samples-1) = fragment;
    ptr = ptr + samples;
end

%% 全局归一化
full_signal = full_signal / max(abs(full_signal));

%% 播放音频
sound(full_signal, fs);

%% 波形生成函数
function wave = key(midi_p, duration, volume, fs)
    freq = 440 * 2^((midi_p - 69)/12); % MIDI转频率
    t = 0:1/fs:duration;
    t = t(1:end-1); % 去除最后一个采样点
    
    % ADSR包络
    attack = linspace(0,1, round(0.05*fs));      % 5%攻击
    decay = linspace(1,0.8, round(0.1*fs));      % 10%衰减
    sustain = 0.8 * ones(1, length(t)-length(attack)-length(decay));
    release = linspace(0.8,0, round(0.05*fs));  % 5%释放
    
    env = [attack, decay, sustain, release];
    env = [env, zeros(1, length(t)-length(env))]; % 补零
    env = env(1:length(t)); % 确保长度匹配
    
    % 生成带包络的正弦波
    wave = volume * sin(2*pi*freq*t) .* env;
end