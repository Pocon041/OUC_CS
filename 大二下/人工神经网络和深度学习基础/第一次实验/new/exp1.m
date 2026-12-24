clc ;close;clear;

midi = readmidi('卡农.mid');
notes = midiInfo(midi,0);

notes_new = notes(:, 1:6);

