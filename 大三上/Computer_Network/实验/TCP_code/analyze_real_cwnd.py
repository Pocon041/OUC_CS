import re
import csv
import matplotlib.pyplot as plt
from datetime import datetime

def parse_real_cwnd_from_log(log_file):
    cwnd_records = []
    
    with open(log_file, 'r', encoding='utf-8', errors='ignore') as f:
        for line in f:
            match = re.search(r'CWND_STATE seq=(\d+) cwnd=(\d+) ssthresh=(\d+)', line)
            if match:
                seq = int(match.group(1))
                cwnd = int(match.group(2))
                ssthresh = int(match.group(3))
                
                cwnd_records.append({
                    'seq': seq,
                    'cwnd': cwnd,
                    'ssthresh': ssthresh
                })
    
    return cwnd_records

def export_real_cwnd_to_csv(records, output_file):
    with open(output_file, 'w', newline='', encoding='utf-8') as f:
        writer = csv.writer(f)
        writer.writerow(['Round', 'cwnd', 'ssthresh', 'Type'])
        
        for i, record in enumerate(records):
            writer.writerow([i, record['cwnd'], record['ssthresh'], ''])
    
    print(f'已导出真实cwnd数据: {output_file}')
    print(f'  总记录数: {len(records)}')
    if records:
        print(f'  cwnd范围: {min(r["cwnd"] for r in records)} - {max(r["cwnd"] for r in records)}')
        print(f'  ssthresh范围: {min(r["ssthresh"] for r in records)} - {max(r["ssthresh"] for r in records)}')

def aggregate_by_rtt(records):
    """按RTT聚合数据：每个cwnd窗口大小的包为一个RTT"""
    rtt_data = []
    i = 0
    rtt_num = 0
    
    while i < len(records):
        window_size = max(records[i]['cwnd'], 1)
        end_idx = min(i + window_size, len(records))
        
        # 取这个RTT内的平均cwnd和ssthresh
        cwnd_avg = sum(r['cwnd'] for r in records[i:end_idx]) / (end_idx - i)
        ssthresh_avg = sum(r['ssthresh'] for r in records[i:end_idx]) / (end_idx - i)
        
        rtt_data.append({
            'rtt': rtt_num,
            'cwnd': cwnd_avg,
            'ssthresh': ssthresh_avg
        })
        
        i = end_idx
        rtt_num += 1
    
    return rtt_data

def plot_real_cwnd(records, output_file):
    if not records:
        print('没有cwnd数据可绘制')
        return
    
    # 按传输轮次绘制
    rounds = list(range(len(records)))
    cwnds = [r['cwnd'] for r in records]
    ssthreshs = [r['ssthresh'] for r in records]
    
    # 按RTT聚合绘制
    rtt_data = aggregate_by_rtt(records)
    rtts = [r['rtt'] for r in rtt_data]
    rtt_cwnds = [r['cwnd'] for r in rtt_data]
    rtt_ssthreshs = [r['ssthresh'] for r in rtt_data]
    
    plt.style.use('ggplot')
    fig, (ax1, ax2) = plt.subplots(2, 1, figsize=(14, 12))
    
    # 图1: 按传输轮次
    ax1.plot(rounds, cwnds, color='#1f77b4', linewidth=1.5, alpha=0.7, label='Real cwnd')
    ax1.step(rounds, ssthreshs, where='post', color='#d62728', 
            linestyle='--', linewidth=1.5, label='Real ssthresh')
    ax1.set_xlabel('Transmission Rounds (Packets Sent)', fontsize=12)
    ax1.set_ylabel('Window Size (Packets)', fontsize=12)
    ax1.set_title('Congestion Window by Transmission Rounds', fontsize=13)
    ax1.grid(True, linestyle=':', alpha=0.6)
    ax1.legend(loc='upper right')
    
    # 图2: 按RTT
    ax2.plot(rtts, rtt_cwnds, color='#1f77b4', linewidth=2, marker='o', 
             markersize=4, label='Real cwnd (RTT avg)')
    ax2.step(rtts, rtt_ssthreshs, where='post', color='#d62728', 
            linestyle='--', linewidth=1.5, label='Real ssthresh (RTT avg)')
    ax2.set_xlabel('RTT (Round Trip Time)', fontsize=12)
    ax2.set_ylabel('Window Size (Packets)', fontsize=12)
    ax2.set_title('Congestion Window by RTT', fontsize=13)
    ax2.grid(True, linestyle=':', alpha=0.6)
    ax2.legend(loc='upper right')
    
    plt.tight_layout()
    plt.savefig(output_file, dpi=300)
    print(f'已生成真实cwnd图表: {output_file}')
    print(f'  总RTT数: {len(rtt_data)}')

def main():
    log_file = 'cwnd_log.txt'
    
    print('正在从cwnd日志中提取真实数据...')
    records = parse_real_cwnd_from_log(log_file)
    
    if not records:
        print('错误：未找到cwnd_log.txt或文件中无CWND_STATE记录')
        print('请先在IDE中重新运行Java程序（TestRun.java）生成新日志')
        return
    
    export_real_cwnd_to_csv(records, 'real_cwnd_data.csv')
    plot_real_cwnd(records, 'real_cwnd_analysis.png')
    
    print('\n分析完成！')
    print('- CSV数据: real_cwnd_data.csv')
    print('- 可视化图表: real_cwnd_analysis.png')

if __name__ == '__main__':
    main()
