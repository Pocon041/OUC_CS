package main

import (
	"fmt"
	"time"
)

func fibonacci(n int) int {
	if n <= 1 {
		return n
	}
	return fibonacci(n-1) + fibonacci(n-2)
}

func main() {
	start := time.Now()

	fmt.Println("斐波那契数列前五十项：")
	for i := 0; i < 50; i++ {
		fmt.Println(fibonacci(i))
	}

	elapsed := time.Since(start)
	fmt.Printf("程序运行时间：%s\n", elapsed)
}
