#include<iostream>

int factorial(int n, int result = 1)
{
    if (n <= 1)
    {
        return result;
    }
    return factorial(n - 1, n * result);
}

int main()
{
	int number = 10;
	std::cout << "Factorial of " <<number << " is " << factorial(number) << std::endl;
	return 0;
}