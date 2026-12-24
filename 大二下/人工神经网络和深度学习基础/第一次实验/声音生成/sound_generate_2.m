clc; clear;
fs = 44100;    
bpm = 100;      

%% 数据结构说明：
% 每行格式：[时值分母, 音符1_MIDI,音量, 音符2_MIDI,音量,...] 
% 单音示例： [4,  60,0.8,  NaN,NaN]  
% 和弦示例： [8,  60,0.5,  64,0.7,  67,0.3] 
notes = [
    4,  60,0.8,  NaN,NaN,   NaN,NaN;   % 单音C4
   8,  60,0.5,  64,0.7,   67,0.3;     % C大三和弦
   2,  72,1.0,  NaN,NaN,   NaN,NaN;   % 单音C5
   4,  65,0.6,  69,0.4,   72,0.3      % F大三和弦
];

full_signal = [];
for i = 1:size(notes,1)
    note_type = notes(i,1);
    params = notes(i,2:end); 
    duration = (60/bpm) * (4/note_type);
    
    % 和弦生成核心逻辑
    chord_wave = [];
    for j = 1:2:length(params)
        midi_p = params(j);
        vol = params(j+1);
        
        if ~isnan(midi_p) && ~isnan(vol)
            wave = key(midi_p, duration, vol, fs);
            if isempty(chord_wave)
                chord_wave = wave;
            else
                % 简单叠加波形
                min_len = min(length(chord_wave), length(wave));
                chord_wave(1:min_len) = chord_wave(1:min_len) + wave(1:min_len);
            end
        end
    end
    
    full_signal = [full_signal, chord_wave];
end

%% 基础保护措施
full_signal = full_signal / max(abs(full_signal));  % 全局归一化
sound(full_signal, fs);

%% 波形函数保持原样
function output = key(p, duration, volume, fs)
    t = 0 : 1/fs : duration;  
    freq = 440 * 2^((p-69)/12);  
    wave = sin(2*pi*freq*t);     
    
    volume = max(0, min(1, volume));  
    output = wave * volume;           
    
    fade_len = round(0.01*fs);
    fade_in = linspace(0,1,fade_len);
    fade_out = linspace(1,0,fade_len);
    output(1:fade_len) = output(1:fade_len) .* fade_in;
    output(end-fade_len+1:end) = output(end-fade_len+1:end) .* fade_out;
end
