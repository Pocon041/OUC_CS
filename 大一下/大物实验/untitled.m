% 输入数据
force = [0, 3.5, 7.0, 10.5, 14.0, 17.5, 21.0, 24.5]; % 施加的力，单位为N
length = [2.62, 2.81, 3.15, 3.50, 3.82, 4.16, 4.46, 4.72]; % 光杠杆法测得的位移差，单位为m

% 计算相邻数据点之间的斜率
slope = diff(length) ./ diff(force); % 斜率即为长度变化与力变化的比值

% 绘制力与位移差的图表
figure;
plot(force, length, 'o-');
xlabel('Force (N)');
ylabel('Displacement (m)');
title('Force vs. Displacement for Metal Wire');

% 在图表上显示斜率
for i = 1:length(slope)
    text(force(i), length(i), ['Slope: ', num2str(slope(i))]);
end