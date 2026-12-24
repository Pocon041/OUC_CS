package com.ouc.tcp.test;

import java.io.BufferedWriter;
import java.io.File;
import java.io.FileWriter;
import java.io.IOException;
import java.util.Vector;

import com.ouc.tcp.client.TCP_Receiver_ADT;
import com.ouc.tcp.message.*;

public class TCP_Receiver extends TCP_Receiver_ADT {
    
    // ========== VERSION SELECT ==========
    // 1 = RDT 1.0 (Reliable Channel)
    // 2 = RDT 2.0 (Bit Errors, ACK/NAK)
    // 3 = RDT 2.1 (Handle Corrupt ACK/NAK)
    // 4 = RDT 2.2 (ACK Only, No NAK)
    // 5 = RDT 3.0 (Timeout Retransmit)
    // 6 = SR (Selective Repeat)
    private static final int VERSION = 2;  // 当前测试版本
    // ====================================
    
    private TCP_PACKET ackPack;
    private int expectedSeq = 0;  // �?开�?
    private int lastAckSeq = -1;  // 初始�?1表示还没有成功的ACK
    private SR_ReceiveWindow window;

    public TCP_Receiver() {
        super();
        super.initTCP_Receiver(this);
        if (VERSION == 6) {
            window = new SR_ReceiveWindow(client);
        }
        System.out.println("TCP_Receiver: RDT version " + VERSION);
    }

    @Override
    public void rdt_recv(TCP_PACKET recvPack) {
        int seqInPack = recvPack.getTcpH().getTh_seq();
        System.out.println("Received packet seq: " + seqInPack);
        
        switch (VERSION) {
            case 1:
                handleRDT10(recvPack);
                break;
            case 2:
                handleRDT20(recvPack);
                break;
            case 3:
                handleRDT21(recvPack);
                break;
            case 4:
            case 5:
                handleRDT22_30(recvPack);
                break;
            case 6:
                handleSR(recvPack);
                break;
        }
    }
    
    private void handleRDT10(TCP_PACKET recvPack) {
        dataQueue.add(recvPack.getTcpS().getData());
        deliver_data();
    }
    
    private void handleRDT20(TCP_PACKET recvPack) {
        // RDT 2.0: 只处理位错，不处理丢包，不需要序列号
        // 位错�?eflag=2 控制，通过校验和检�?
        if (CheckSum.computeChkSum(recvPack) == recvPack.getTcpH().getTh_sum()) {
            // 数据正确，发�?ACK
            System.out.println("Checksum OK, sending ACK");
            tcpH.setTh_ack(recvPack.getTcpH().getTh_seq());
            ackPack = new TCP_PACKET(tcpH, tcpS, recvPack.getSourceAddr());
            tcpH.setTh_sum(CheckSum.computeChkSum(ackPack));
            reply(ackPack);
            dataQueue.add(recvPack.getTcpS().getData());
            deliver_data();
        } else {
            // 数据损坏，发�?NAK (�?ack=-1 表示)
            System.out.println("*** DATA CORRUPTED! Sending NAK ***");
            tcpH.setTh_ack(-1);
            ackPack = new TCP_PACKET(tcpH, tcpS, recvPack.getSourceAddr());
            tcpH.setTh_sum(CheckSum.computeChkSum(ackPack));
            reply(ackPack);
        }
    }
    
    private void handleRDT21(TCP_PACKET recvPack) {
        // RDT 2.1: 处理位错 + 序列号判断重复包
        // 位错�?eflag=2 控制
        int seqInPack = recvPack.getTcpH().getTh_seq();
        
        if (CheckSum.computeChkSum(recvPack) == recvPack.getTcpH().getTh_sum()) {
            if (seqInPack == expectedSeq) {
                // 新包，正确接�?
                System.out.println("Packet OK, sending ACK: " + seqInPack);
                tcpH.setTh_ack(seqInPack);
                ackPack = new TCP_PACKET(tcpH, tcpS, recvPack.getSourceAddr());
                tcpH.setTh_sum(CheckSum.computeChkSum(ackPack));
                reply(ackPack);
                dataQueue.add(recvPack.getTcpS().getData());
                deliver_data();
                lastAckSeq = seqInPack;
                expectedSeq++;
            } else {
                // 重复包，发送上一个成功的 ACK
                System.out.println("Duplicate packet seq=" + seqInPack + ", expected=" + expectedSeq + ", resending ACK: " + lastAckSeq);
                tcpH.setTh_ack(lastAckSeq);
                ackPack = new TCP_PACKET(tcpH, tcpS, recvPack.getSourceAddr());
                tcpH.setTh_sum(CheckSum.computeChkSum(ackPack));
                reply(ackPack);
            }
        } else {
            // 数据损坏，发�?NAK
            System.out.println("*** DATA CORRUPTED! Sending NAK ***");
            tcpH.setTh_ack(-1);
            ackPack = new TCP_PACKET(tcpH, tcpS, recvPack.getSourceAddr());
            tcpH.setTh_sum(CheckSum.computeChkSum(ackPack));
            reply(ackPack);
        }
    }
    
    private void handleRDT22_30(TCP_PACKET recvPack) {
        // RDT 2.2: 无NAK，用重复ACK代替
        // RDT 3.0: 同上，但支持丢包（由发送方超时处理�?
        int seqInPack = recvPack.getTcpH().getTh_seq();
        
        if (CheckSum.computeChkSum(recvPack) == recvPack.getTcpH().getTh_sum() 
            && seqInPack == expectedSeq) {
            // 新包，正确接�?
            System.out.println("Packet OK, sending ACK: " + seqInPack);
            tcpH.setTh_ack(seqInPack);
            ackPack = new TCP_PACKET(tcpH, tcpS, recvPack.getSourceAddr());
            tcpH.setTh_sum(CheckSum.computeChkSum(ackPack));
            reply(ackPack);
            lastAckSeq = seqInPack;
            dataQueue.add(recvPack.getTcpS().getData());
            deliver_data();
            expectedSeq++;
        } else {
            // 数据损坏或重复包，发送上一个成功的 ACK（重复ACK代替NAK�?
            if (CheckSum.computeChkSum(recvPack) != recvPack.getTcpH().getTh_sum()) {
                System.out.println("*** DATA CORRUPTED! Resending last ACK: " + lastAckSeq + " ***");
            } else {
                System.out.println("Duplicate/Wrong seq=" + seqInPack + ", expected=" + expectedSeq + ", resending last ACK: " + lastAckSeq);
            }
            tcpH.setTh_ack(lastAckSeq);
            ackPack = new TCP_PACKET(tcpH, tcpS, recvPack.getSourceAddr());
            tcpH.setTh_sum(CheckSum.computeChkSum(ackPack));
            reply(ackPack);
        }
    }
    
    private void handleSR(TCP_PACKET recvPack) {
        int seqInPack = recvPack.getTcpH().getTh_seq();
        if (CheckSum.computeChkSum(recvPack) == recvPack.getTcpH().getTh_sum() 
            && seqInPack >= window.base && seqInPack < window.base + window.size) {
            tcpH.setTh_ack(seqInPack);
            ackPack = new TCP_PACKET(tcpH, tcpS, recvPack.getSourceAddr());
            tcpH.setTh_sum(CheckSum.computeChkSum(ackPack));
            reply(ackPack);
            
            try {
                Vector<TCP_PACKET> packets = window.recvPacket(recvPack.clone());
                if (packets != null && packets.size() > 0) {
                    for (int i = 0; i < packets.size(); i++) {
                        dataQueue.add(packets.get(i).getTcpS().getData());
                    }
                    deliver_data();
                }
            } catch (CloneNotSupportedException e) {
                e.printStackTrace();
            }
        } else if (seqInPack < window.base && seqInPack >= window.base - window.size) {
            tcpH.setTh_ack(seqInPack);
            ackPack = new TCP_PACKET(tcpH, tcpS, recvPack.getSourceAddr());
            tcpH.setTh_sum(CheckSum.computeChkSum(ackPack));
            reply(ackPack);
        }
    }

    @Override
    public void deliver_data() {
        File fw = new File("recvData.txt");
        BufferedWriter writer;
        try {
            writer = new BufferedWriter(new FileWriter(fw, true));
            while (!dataQueue.isEmpty()) {
                int[] data = dataQueue.poll();
                for (int i = 0; i < data.length; i++) {
                    writer.write(data[i] + "\n");
                }
                writer.flush();
            }
            writer.close();
        } catch (IOException e) {
            e.printStackTrace();
        }
    }

    @Override
    public void reply(TCP_PACKET replyPack) {
        byte eflag;
        switch (VERSION) {
            case 1: eflag = (byte)0; break;
            case 2:
            case 3:
            case 4: eflag = (byte)2; break;
            default: eflag = (byte)7; break;
        }
        tcpH.setTh_eflag(eflag);
        client.send(replyPack);
    }
}
