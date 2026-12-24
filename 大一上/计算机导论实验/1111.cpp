#include <stdio.h>
#include <gmp.h>

void fibonacci(int n) {
    mpz_t a, b, c;
    mpz_init(a);
    mpz_init(b);
    mpz_init(c);

    mpz_set_ui(a, 0);
    mpz_set_ui(b, 1);

    printf("F(1) = 0\n");
    printf("F(2) = 1\n");

    int i;
    for (i = 3; i <= n; i++) {
        mpz_add(c, a, b);
        printf("F(%d) = ", i);
        mpz_out_str(stdout, 10, c);
        printf("\n");

        mpz_set(a, b);
        mpz_set(b, c);
    }

    mpz_clear(a);
    mpz_clear(b);
    mpz_clear(c);
}

int main() {
    int n = 50;
    fibonacci(n);

    return 0;
}
