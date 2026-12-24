#ifndef TIME_H_
#define TIME_H_

class Clock {
	public:
		Clock(int Nhour=0, int Nmin=0, int Nsec=0);
		void settime(int Nhour=0, int Nmin=0, int Nsec=0);
		void showtime();
	private:
		int hour;
		int min;
		int sec;
};

#endif // !TIME_H_
