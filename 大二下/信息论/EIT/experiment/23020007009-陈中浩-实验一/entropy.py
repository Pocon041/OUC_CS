import math


def cal_entropy(P):
    entropy = 0.0
    for p in P:
        if p > 0:
            entropy += -p * math.log2(p)
    return entropy


def is_valid_p(P):
    if any(p < 0 for p in P):
        print("错误：存在负概率值！")
        return False
    sum_p = sum(P)
    if not math.isclose(sum_p, 1.0, rel_tol=1e-9):
        print(f"概率和应为1，当前和为{sum_p:.10f}")
        return False
    return True


def get_probabilities():
    while True:
        try:
            input_str = input("请输入概率值（空格或逗号分隔）：").replace(',', ' ')
            P = list(map(float, input_str.split()))

            if len(P) < 1:
                print("至少需要输入一个概率值")
                continue

            if is_valid_p(P):
                return P
            print("请重新输入")
        except ValueError:
            print("输入格式错误，请确保输入数字")


if __name__ == "__main__":
    P = get_probabilities()
    entropy = cal_entropy(P)
    print(f"概率空间：{P}")
    print(f"熵：{entropy:.4f} bits")
