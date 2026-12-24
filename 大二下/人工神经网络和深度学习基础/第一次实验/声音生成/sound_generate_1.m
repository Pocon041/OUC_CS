clc; clear;
fs = 44100;    % 采样率
bpm = 100;      % 曲速

notes = [
    % MIDI编号  时值分母  音量
    60, 4,  0.8;  % C4，四分音符，80%音量
    62, 8,  0.5;  % D4，二分音符，50%音量
    64, 4,  1.0;  % E4，八分音符，最大音量
    65, 8,  0.7;  % F4，四分音符，70%音量
    67, 4,  0.3;
    69, 8,  0.5;
    71, 4,  0.7;
    72, 8,  1.0;
];

full_signal = [];
for i = 1:size(notes,1)
    p = notes(i,1);                % 音高
    note_type = notes(i,2);        % 时值分母
    volume = notes(i,3);           % 音量
    
    % 计算音符实际时长
    duration = (60/bpm) * (4/note_type);  
    
    % 生成音频信号
    wave = key(p, duration, volume, fs);  
    full_signal = [full_signal, wave];
end

% 播放并保存
sound(full_signal, fs);
%audiowrite('music_with_volume.wav', full_signal, fs);

% 音符生成函数 (修改参数为实际持续时间)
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

