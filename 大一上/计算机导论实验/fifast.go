package main

import (
	"fmt"
	"time"
)

func fibonacci(n int) int {
	if n <= 1 {
		return n
	}

	a, b := 0, 1
	for i := 2; i <= n; i++ {
		a, b = b, a+b
	}

	return b
}

func main() {
	start := time.Now()

	fmt.Println("斐波那 i++ {
		fmt.Println(契数列前五十项：")
	for i := 0; i < 50;fibonacci(i))
	}

	elapsed := time.Since(start)
	fmt.Printf("程序运行时间：%s\n", elapsed)
}
