package com.ouc.tcp.test;

import com.ouc.tcp.client.TCP_Sender_ADT;
import com.ouc.tcp.client.UDT_RetransTask;
import com.ouc.tcp.client.UDT_Timer;
import com.ouc.tcp.message.*;

public class TCP_Sender extends TCP_Sender_ADT {
    
    // ========== VERSION SELECT ==========
    // 1 = RDT 1.0 (Reliable Channel)
    // 2 = RDT 2.0 (Bit Errors, ACK/NAK)
    // 3 = RDT 2.1 (Handle Corrupt ACK/NAK)
    // 4 = RDT 2.2 (ACK Only, No NAK)
    // 5 = RDT 3.0 (Timeout Retransmit)
    // 6 = SR (Selective Repeat)
    private static final int VERSION = 2;  // 当前测试版本
    // ====================================
    
    private TCP_PACKET tcpPack;
    private UDT_Timer timer;
    private SR_SendWindow window;

    public TCP_Sender() {
        super();
        super.initTCP_Sender(this);
        if (VERSION == 6) {
            window = new SR_SendWindow(client);
        }
        System.out.println("TCP_Sender: RDT version " + VERSION);
    }

    @Override
    public void rdt_send(int dataIndex, int[] appData) {
        tcpH = new TCP_HEADER();
        tcpS = new TCP_SEGMENT();
        tcpH.setTh_seq(dataIndex);
        tcpS.setData(appData);
        
        if (VERSION >= 2) {
            tcpH.setTh_sum((short)0);
            tcpPack = new TCP_PACKET(tcpH, tcpS, destinAddr);
            tcpH.setTh_sum(CheckSum.computeChkSum(tcpPack));
            tcpPack.setTcpH(tcpH);
        } else {
            tcpPack = new TCP_PACKET(tcpH, tcpS, destinAddr);
        }

        if (VERSION == 6) {
            while (window.isFull()) {}
            try {
                window.sendPacket(tcpPack.clone());
            } catch (CloneNotSupportedException e) {
                e.printStackTrace();
            }
        } else {
            udt_send(tcpPack);
            
            if (VERSION == 5) {
                timer = new UDT_Timer();
                UDT_RetransTask retransTask = new UDT_RetransTask(client, tcpPack);
                timer.schedule(retransTask, 3000, 3000);
            }
            
            if (VERSION >= 2) {
                waitACK();
            }
        }
    }

    @Override
    public void udt_send(TCP_PACKET stcpPack) {
        byte eflag;
        switch (VERSION) {
            case 1: eflag = (byte)0; break;
            case 2: 
            case 3: 
            case 4: eflag = (byte)2; break;
            default: eflag = (byte)7; break;
        }
        tcpH.setTh_eflag(eflag);
        client.send(stcpPack);
    }

    @Override
    public void waitACK() {
        if (VERSION == 1 || VERSION == 6) return;
        
        while (true) {
            if (!ackQueue.isEmpty()) {
                int ack = ackQueue.poll();
                
                if (VERSION == 2) {
                    // RDT 2.0: ACK �?NAK
                    if (ack == -1) {
                        // NAK - 重传
                        System.out.println("Received NAK, retransmitting...");
                        udt_send(tcpPack);
                    } else {
                        // ACK - 继续下一�?
                        System.out.println("Received ACK: " + ack);
                        break;
                    }
                } else if (VERSION == 3) {
                    // RDT 2.1: ACK/NAK + 序列�?
                    if (ack == -1) {
                        // NAK 或损坏的 ACK - 重传
                        System.out.println("Received NAK, retransmitting...");
                        udt_send(tcpPack);
                    } else if (ack == tcpPack.getTcpH().getTh_seq()) {
                        // 正确�?ACK
                        System.out.println("Received ACK: " + ack);
                        break;
                    } else {
                        // 重复 ACK（上一个包的）- 重传当前�?
                        System.out.println("Received duplicate ACK: " + ack + ", retransmitting...");
                        udt_send(tcpPack);
                    }
                } else if (VERSION == 4) {
                    // RDT 2.2: 只有 ACK，无 NAK
                    if (ack == tcpPack.getTcpH().getTh_seq()) {
                        System.out.println("Received ACK: " + ack);
                        break;
                    } else {
                        // 重复 ACK - 重传
                        System.out.println("Received duplicate ACK: " + ack + ", retransmitting...");
                        udt_send(tcpPack);
                    }
                } else if (VERSION == 5) {
                    // RDT 3.0: ACK + 超时
                    if (ack == tcpPack.getTcpH().getTh_seq()) {
                        System.out.println("Received ACK: " + ack);
                        if (timer != null) {
                            timer.cancel();
                        }
                        break;
                    } else {
                        // 重复 ACK - 忽略，等待超时或正确 ACK
                        System.out.println("Received duplicate ACK: " + ack + ", waiting...");
                    }
                }
            }
        }
    }

    @Override
    public void recv(TCP_PACKET recvPack) {
        if (VERSION == 1) return;
        
        if (VERSION == 6) {
            if (CheckSum.computeChkSum(recvPack) == recvPack.getTcpH().getTh_sum()) {
                window.recvPacket(recvPack);
            }
            return;
        }
        
        if (CheckSum.computeChkSum(recvPack) == recvPack.getTcpH().getTh_sum()) {
            ackQueue.add(recvPack.getTcpH().getTh_ack());
        } else {
            // ACK corrupted
            System.out.println("*** ACK CORRUPTED! ***");
            if (VERSION == 2 || VERSION == 3) {
                ackQueue.add(-1);  // Treat as NAK
            }
            // VERSION 4/5: ignore corrupted ACK, wait for timeout or next ACK
        }
    }
}
