len = length(R
R_mean = mean(R);

Ua = sqrt(sum((R(1,:)-R_mean).^2)/(len*(len-1)));

lamda = 5.893*10.^(-9) % 钠灯光源波长

Ud = 0.000005;    %实验仪器误差
Dm = 8.586*10.^(-6)  % 30级暗纹直径
Dn = 7.075.^(-6) %20级暗纹直径
m = 30
n = 20
Ub = Ud * sqrt(4 * Dm.^2 + 4 * Dn.^2)/(4*(m - n)*lamda);
Ub2 = Ud / sqrt(3) 
Ur = sqrt(Ua.^2 + Ub.^2); 
Ur2 = sqrt(Ua.^2 + Ub2.^2);
Er = Ur/R_mean * 100; 
