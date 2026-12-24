figure
plot(I,rmax)
title("峰值波长和电流大小的关系(红光)")
xlabel("电流（mA)")
ylabel("峰值波长(nm)")

figure
plot(I,gmax)
title("峰值波长和电流大小的关系(绿光)")
xlabel("电流（mA)")
ylabel("峰值波长(nm)")

figure
plot(I,bmax)
title("峰值波长和电流大小的关系(蓝光)")
xlabel("电流（mA)")
ylabel("峰值波长(nm)")

figure
plot(I,r)
title("光谱积分强度和电流大小的关系(红光)")
xlabel("电流（mA)")
ylabel("积分强度(nm)")

figure
plot(I,g)
title("光谱积分强度和电流大小的关系(绿光)")
xlabel("电流（mA)")
ylabel("积分强度(nm)")

figure
plot(I,b)
title("光谱积分强度和电流大小的关系(蓝光)")
xlabel("电流（mA)")
ylabel("积分强度(nm)")