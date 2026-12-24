import re
from datetime import datetime
import matplotlib.pyplot as plt
import matplotlib.dates as mdates
from collections import defaultdict
import numpy as np

plt.rcParams['font.sans-serif'] = ['SimHei', 'Microsoft YaHei']
plt.rcParams['axes.unicode_minus'] = False

def parse_log_file_complete(log_path):
    senders = []
    
    with open(log_path, 'r', encoding='utf-8') as f:
        content = f.read()
    
    sections = content.split('\n\n')
    
    for section in sections:
        if not section.strip():
            continue
        
        lines = section.strip().split('\n')
        
        sender_info = {}
        data_packets = []
        ack_packets = []
        
        first_line = lines[0]
        if re.match(r'192\.168\.\d+\.\d+:\d+', first_line):
            parts = first_line.split('\t')
            sender_info['address'] = parts[0]
            if len(parts) > 1:
                sender_info['total'] = int(parts[1])
                sender_info['success_rate'] = parts[2]
        
        for line in lines[1:]:
            data_match = re.match(r'\s*(\d{4}-\d{2}-\d{2} \d{2}:\d{2}:\d{2}:\d{3}) CST\s+(\*Re: )?DATA_seq: (\d+)\s*(LOSS|WRONG|DELAY)?\s*(ACKed|NO_ACK)?', line)
            if data_match:
                timestamp_str = data_match.group(1)
                is_retransmit = data_match.group(2) is not None
                seq = int(data_match.group(3))
                error_type = data_match.group(4)
                ack_status = data_match.group(5)
                
                timestamp = datetime.strptime(timestamp_str, '%Y-%m-%d %H:%M:%S:%f')
                
                data_packets.append({
                    'timestamp': timestamp,
                    'seq': seq,
                    'is_retransmit': is_retransmit,
                    'error_type': error_type,
                    'ack_status': ack_status
                })
            
            ack_match = re.match(r'\s*(\d{4}-\d{2}-\d{2} \d{2}:\d{2}:\d{2}:\d{3}) CST\s+ACK_ack: (\d+)', line)
            if ack_match:
                timestamp_str = ack_match.group(1)
                ack_num = int(ack_match.group(2))
                
                timestamp = datetime.strptime(timestamp_str, '%Y-%m-%d %H:%M:%S:%f')
                
                ack_packets.append({
                    'timestamp': timestamp,
                    'ack': ack_num
                })
        
        if data_packets or ack_packets:
            senders.append({
                'info': sender_info,
                'data': data_packets,
                'acks': ack_packets
            })
    
    return senders

def calculate_cwnd_and_events(data_packets, ack_packets):
    if not data_packets and not ack_packets:
        return [], [], []
    
    cwnd_data = []
    events = []
    
    ssthresh = 16
    min_ssthresh = 16
    cwnd = 1
    dup_ack_count = 0
    last_ack = 0
    
    all_events = []
    
    for pkt in data_packets:
        all_events.append({
            'time': pkt['timestamp'],
            'type': 'data',
            'data': pkt
        })
    
    for ack in ack_packets:
        all_events.append({
            'time': ack['timestamp'],
            'type': 'ack',
            'data': ack
        })
    
    if not all_events:
        return [], [], []
    
    all_events.sort(key=lambda x: x['time'])
    
    in_fast_recovery = False
    base_time = all_events[0]['time']
    
    retransmit_seqs = set()
    for pkt in data_packets:
        if pkt['is_retransmit']:
            retransmit_seqs.add(pkt['seq'])
    
    last_ack_time = base_time
    timeout_detected = {}
    
    for event in all_events:
        timestamp = event['time']
        
        if event['type'] == 'data':
            pkt = event['data']
            
            if pkt['is_retransmit']:
                if pkt['seq'] not in timeout_detected and not in_fast_recovery:
                    timeout_time = last_ack_time
                    timeout_detected[pkt['seq']] = True
                    
                    old_cwnd = cwnd
                    from datetime import timedelta
                    
                    cwnd_data.append({
                        'time': timeout_time,
                        'cwnd': old_cwnd,
                        'ssthresh': ssthresh,
                        'rtt': (timeout_time - base_time).total_seconds()
                    })
                    
                    events.append({
                        'time': timeout_time,
                        'type': 'timeout',
                        'desc': f'超时重传 seq={pkt["seq"]}'
                    })
                    
                    new_ssthresh = max(int(old_cwnd / 2), 2)
                    ssthresh = min(min_ssthresh, new_ssthresh)
                    min_ssthresh = ssthresh
                    cwnd = 1
                    
                    cwnd_data.append({
                        'time': timeout_time + timedelta(microseconds=1),
                        'cwnd': cwnd,
                        'ssthresh': ssthresh,
                        'rtt': (timeout_time - base_time).total_seconds()
                    })
                    
                    dup_ack_count = 0
                    in_fast_recovery = False
        
        elif event['type'] == 'ack':
            ack_pkt = event['data']
            ack_num = ack_pkt['ack']
            
            if ack_num > last_ack:
                new_acks = (ack_num - last_ack) // 100
                
                if in_fast_recovery:
                    cwnd = ssthresh
                    in_fast_recovery = False
                    events.append({
                        'time': timestamp,
                        'type': 'recovery_exit',
                        'desc': '退出快速恢复'
                    })
                else:
                    for _ in range(new_acks):
                        if cwnd < ssthresh:
                            # cwnd = min(cwnd + 1, ssthresh)
                            cwnd = cwnd * 2
                        else:
                            # cwnd += 1.0 / cwnd
                            cwnd = cwnd + 1.0
                
                last_ack = ack_num
                last_ack_time = timestamp
                dup_ack_count = 0
            
            elif ack_num == last_ack and ack_num > 0:
                dup_ack_count += 1
                
                if dup_ack_count == 3 and not in_fast_recovery:
                    events.append({
                        'time': timestamp,
                        'type': 'fast_recovery',
                        'desc': f'3-ACK快速恢复 ack={ack_num}'
                    })
                    new_ssthresh = max(int(cwnd / 2), 2)
                    ssthresh = min(min_ssthresh, new_ssthresh)
                    min_ssthresh = ssthresh
                    cwnd = ssthresh + 3
                    in_fast_recovery = True
        
        cwnd_data.append({
            'time': timestamp,
            'cwnd': cwnd,
            'ssthresh': ssthresh,
            'rtt': (timestamp - base_time).total_seconds()
        })
    
    return cwnd_data, events, ssthresh

def export_to_csv(cwnd_data, events, filename):
    if not cwnd_data:
        print('无数据可导出')
        return
    
    import csv
    
    event_dict = {}
    for event in events:
        for i, d in enumerate(cwnd_data):
            if abs((d['time'] - event['time']).total_seconds()) < 0.001:
                event_dict[i] = event['type']
                break
    
    with open(filename, 'w', newline='', encoding='utf-8') as f:
        writer = csv.writer(f)
        writer.writerow(['Round', 'cwnd', 'ssthresh', 'Type'])
        
        for i, d in enumerate(cwnd_data):
            event_type = event_dict.get(i, '')
            if event_type == 'timeout':
                event_type = 'Timeout'
            elif event_type == 'fast_recovery':
                event_type = 'FastRecoveryStart'
            elif event_type == 'recovery_exit':
                event_type = 'RecoveryExit'
            else:
                event_type = ''
            
            writer.writerow([i, round(d['cwnd'], 2), d['ssthresh'], event_type])
    
    print(f'已导出: {filename}')

def plot_cwnd_over_rtt(cwnd_data, events, sender_num=1):
    if not cwnd_data:
        print(f"发送方{sender_num}无cwnd数据")
        return
    
    fig, ax = plt.subplots(figsize=(14, 8))
    
    rtts = [d['rtt'] for d in cwnd_data]
    cwnds = [d['cwnd'] for d in cwnd_data]
    ssthreshs = [d['ssthresh'] for d in cwnd_data]
    
    ax.plot(rtts, cwnds, linewidth=2.5, color='#2E86AB', marker='o', 
            markersize=4, label='拥塞窗口 cwnd', zorder=3)
    
    unique_ssthresh = sorted(set(ssthreshs), reverse=True)
    for i, thresh in enumerate(unique_ssthresh[:3]):
        ax.axhline(y=thresh, color='red', linestyle='--', linewidth=1.5, 
                   alpha=0.6, label=f'ssthresh = {thresh}')
    
    event_markers = {
        'timeout': {'marker': 's', 'color': '#D62246', 'size': 120, 'label': '超时'},
        'fast_recovery': {'marker': '^', 'color': '#F77F00', 'size': 120, 'label': '3-ACK快速恢复'},
        'recovery_exit': {'marker': 'v', 'color': '#06A77D', 'size': 100, 'label': '退出快速恢复'}
    }
    
    plotted_labels = set()
    
    for event in events:
        event_rtt = (event['time'] - cwnd_data[0]['time']).total_seconds()
        
        idx = min(range(len(rtts)), key=lambda i: abs(rtts[i] - event_rtt))
        y_val = cwnds[idx]
        
        marker_info = event_markers.get(event['type'], None)
        if marker_info:
            label = marker_info['label'] if marker_info['label'] not in plotted_labels else None
            if label:
                plotted_labels.add(label)
            
            ax.scatter([rtts[idx]], [y_val], marker=marker_info['marker'], 
                      s=marker_info['size'], c=marker_info['color'], 
                      edgecolors='black', linewidths=1.5, zorder=5, label=label)
            
            ax.annotate(event['type'].replace('_', '\n'), 
                       xy=(rtts[idx], y_val), 
                       xytext=(10, 10), textcoords='offset points',
                       fontsize=9, color=marker_info['color'], 
                       fontweight='bold', alpha=0.8)
    
    ax.set_xlabel('往返时延 RTT (秒)', fontsize=13, fontweight='bold')
    ax.set_ylabel('拥塞窗口 cwnd (数据包数)', fontsize=13, fontweight='bold')
    ax.set_title(f'TCP拥塞窗口演化图 - 发送方{sender_num}', fontsize=15, fontweight='bold', pad=20)
    
    ax.grid(True, alpha=0.3, linestyle='--')
    ax.legend(loc='best', fontsize=10, framealpha=0.9)
    
    ax.set_xlim(left=0)
    ax.set_ylim(bottom=0)
    
    plt.tight_layout()
    plt.savefig(f'cwnd_evolution_sender{sender_num}.png', dpi=300, bbox_inches='tight')
    print(f"已生成: cwnd_evolution_sender{sender_num}.png")

def plot_cwnd_over_time(cwnd_data, events, sender_num=1):
    if not cwnd_data:
        print(f"发送方{sender_num}无cwnd数据")
        return
    
    fig, ax = plt.subplots(figsize=(14, 8))
    
    times = [d['time'] for d in cwnd_data]
    cwnds = [d['cwnd'] for d in cwnd_data]
    ssthreshs = [d['ssthresh'] for d in cwnd_data]
    
    ax.plot(times, cwnds, linewidth=2.5, color='#2E86AB', marker='o', 
            markersize=3, label='拥塞窗口 cwnd', zorder=3)
    
    unique_ssthresh = sorted(set(ssthreshs), reverse=True)
    for i, thresh in enumerate(unique_ssthresh[:3]):
        ax.axhline(y=thresh, color='red', linestyle='--', linewidth=1.5, 
                   alpha=0.6, label=f'ssthresh = {thresh}')
    
    event_markers = {
        'timeout': {'marker': 's', 'color': '#D62246', 'size': 150, 'label': '超时'},
        'fast_recovery': {'marker': '^', 'color': '#F77F00', 'size': 150, 'label': '3-ACK快速恢复'},
        'recovery_exit': {'marker': 'v', 'color': '#06A77D', 'size': 120, 'label': '退出快速恢复'}
    }
    
    plotted_labels = set()
    
    for event in events:
        idx = min(range(len(times)), key=lambda i: abs((times[i] - event['time']).total_seconds()))
        y_val = cwnds[idx]
        
        marker_info = event_markers.get(event['type'], None)
        if marker_info:
            label = marker_info['label'] if marker_info['label'] not in plotted_labels else None
            if label:
                plotted_labels.add(label)
            
            ax.scatter([times[idx]], [y_val], marker=marker_info['marker'], 
                      s=marker_info['size'], c=marker_info['color'], 
                      edgecolors='black', linewidths=2, zorder=5, label=label)
    
    ax.set_xlabel('时间', fontsize=13, fontweight='bold')
    ax.set_ylabel('拥塞窗口 cwnd (数据包数)', fontsize=13, fontweight='bold')
    ax.set_title(f'TCP拥塞窗口随时间变化 - 发送方{sender_num}', fontsize=15, fontweight='bold', pad=20)
    
    ax.xaxis.set_major_formatter(mdates.DateFormatter('%H:%M:%S'))
    plt.xticks(rotation=45)
    ax.grid(True, alpha=0.3, linestyle='--')
    ax.legend(loc='best', fontsize=10, framealpha=0.9)
    
    ax.set_ylim(bottom=0)
    
    plt.tight_layout()
    plt.savefig(f'cwnd_time_sender{sender_num}.png', dpi=300, bbox_inches='tight')
    print(f"已生成: cwnd_time_sender{sender_num}.png")

def main():
    log_file = 'Log.txt'
    
    print(f"正在解析日志文件: {log_file}")
    senders = parse_log_file_complete(log_file)
    
    print(f"\n找到 {len(senders)} 个发送方")
    
    all_data = []
    all_acks = []
    
    for i, sender in enumerate(senders, 1):
        print(f"\n{'='*60}")
        print(f"发送方 {i}: {sender['info'].get('address', 'Unknown')}")
        print(f"  数据包: {len(sender['data'])}")
        print(f"  ACK包: {len(sender['acks'])}")
        
        all_data.extend(sender['data'])
        all_acks.extend(sender['acks'])
    
    print(f"\n{'='*60}")
    print(f"合并分析:")
    print(f"  总DATA包: {len(all_data)}")
    print(f"  总ACK包: {len(all_acks)}")
    
    if all_data or all_acks:
        print(f"\n正在计算拥塞窗口...")
        cwnd_data, events, final_ssthresh = calculate_cwnd_and_events(
            all_data, all_acks
        )
        
        print(f"  检测到 {len(events)} 个拥塞控制事件:")
        event_types = {}
        for event in events:
            event_types[event['type']] = event_types.get(event['type'], 0) + 1
        
        for event_type, count in event_types.items():
            print(f"    - {event_type}: {count} 次")
        
        print(f"\n显示部分事件详情:")
        for event in events[:10]:
            print(f"    - {event['type']}: {event['desc']}")
        if len(events) > 10:
            print(f"    ... 还有 {len(events) - 10} 个事件")
        
        print(f"\n正在生成可视化图表...")
        plot_cwnd_over_rtt(cwnd_data, events, "combined")
        plot_cwnd_over_time(cwnd_data, events, "combined")
        
        print(f"\n正在导出CSV数据...")
        export_to_csv(cwnd_data, events, "cwnd_data.csv")

    print(f"\n{'='*60}")
    print("所有拥塞窗口分析完成！")

if __name__ == '__main__':
    main()
