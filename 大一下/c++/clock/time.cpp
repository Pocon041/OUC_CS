#include "time.h"
#include<iostream>

Clock::Clock(int Nhour, int Nmin, int Nsec) {
	hour = Nhour;
	min = Nmin;
	sec = Nsec;
}

void Clock::settime(int Nhour, int Nmin, int Nsec) {
	hour = Nhour;
	min = Nmin;
	sec = Nsec;
}

void Clock::showtime(){
	if (hour < 10) {
		std::cout << 0 << hour << ":" << min << ":" << sec << "\n";
	}
	else if (min < 10) {
		std::cout << hour << ":" << 0 << min << ":" << sec << "\n";
	}
	else if (sec < 10) {
		std::cout << hour << ":" << min << ":" << 0 << sec << "\n";
	}
	else {
		std::cout << hour << ":" << min << ":" << sec << "\n";
	}
}