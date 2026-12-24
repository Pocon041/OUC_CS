import numpy as np
import matplotlib.pyplot as plt
from sklearn.metrics import precision_score, recall_score, f1_score, roc_curve, auc

def print_metrics(all_labels, all_predicted, all_probs):
    """
    Calculates and prints precision, recall, F1-score, and AUC.
    """
    precision = precision_score(all_labels, all_predicted, zero_division=0)
    recall = recall_score(all_labels, all_predicted, zero_division=0)
    f1 = f1_score(all_labels, all_predicted, zero_division=0)
    
    roc_auc = 0.0
    fpr = None
    tpr = None
    if len(np.unique(all_labels)) > 1:
        fpr, tpr, _ = roc_curve(all_labels, all_probs)
        roc_auc = auc(fpr, tpr)
    else:
        # 至少得两类
        roc_auc = float('nan')


    print(f'    Val Precision: {precision:.4f}, Val Recall: {recall:.4f}, Val F1-Score: {f1:.4f}, Val AUC: {roc_auc:.4f}')
    
    return fpr, tpr, roc_auc

def plot_roc_curve(fpr, tpr, roc_auc):
    """
    Plots the ROC curve and saves it to a file.
    """
    if fpr is not None and tpr is not None and not np.isnan(roc_auc):
        plt.figure()
        plt.plot(fpr, tpr, color='darkorange', lw=2, label='ROC curve (area = %0.2f)' % roc_auc)
        plt.plot([0, 1], [0, 1], color='navy', lw=2, linestyle='--')
        plt.xlim([0.0, 1.0])
        plt.ylim([0.0, 1.05])
        plt.xlabel('False Positive Rate')
        plt.ylabel('True Positive Rate')
        plt.title('Receiver Operating Characteristic')
        plt.legend(loc="lower right")
        plt.savefig('roc_curve.png')
        print("ROC curve saved to roc_curve.png")
