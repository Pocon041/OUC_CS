#include<iostream>
#include "time.h"

int main() {
	Clock clock(0,0,0);
	clock.settime(17, 8,13);
	clock.showtime();
}