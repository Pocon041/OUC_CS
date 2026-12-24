import os
import cv2
import numpy as np
from sklearn.model_selection import train_test_split
from sklearn.svm import SVC
from sklearn.metrics import classification_report, roc_curve, auc
import matplotlib.pyplot as plt
from sklearn.preprocessing import LabelEncoder

class ImageDescriptor:
    def __init__(self, color_bins, sobel_bins):
        self.color_bins = color_bins
        self.sobel_bins = sobel_bins

    def describe(self, image):
        features = []
        (h, w) = image.shape[:2]
        (cX, cY) = (int(w * 0.5), int(h * 0.5))

        segments = [(0, cX, 0, cY), (cX, w, 0, cY), (cX, w, cY, h), (0, cX, cY, h)]
        (axesX, axesY) = (int(w * 0.75) // 2, int(h * 0.75) // 2)
        ellipMask = np.zeros(image.shape[:2], dtype="uint8")
        cv2.ellipse(ellipMask, (cX, cY), (axesX, axesY), 0, 0, 360, 255, -1)

        hsv_image = cv2.cvtColor(image, cv2.COLOR_BGR2HSV)
        hist_center_color = self.histogram_3d(hsv_image, ellipMask)
        features.extend(hist_center_color)
        for (startX, endX, startY, endY) in segments:
            cornerMask = np.zeros(image.shape[:2], dtype="uint8")
            cv2.rectangle(cornerMask, (startX, startY), (endX, endY), 255, -1)
            cornerMask = cv2.subtract(cornerMask, ellipMask)
            hist_corner_color = self.histogram_3d(hsv_image, cornerMask)
            features.extend(hist_corner_color)

        # 提取Sobel边缘特征
        gray_image = cv2.cvtColor(image, cv2.COLOR_BGR2GRAY)
        # 计算梯度幅值
        sobel_x = cv2.Sobel(gray_image, cv2.CV_64F, 1, 0, ksize=3)
        sobel_y = cv2.Sobel(gray_image, cv2.CV_64F, 0, 1, ksize=3)
        sobel_magnitude = np.sqrt(sobel_x**2 + sobel_y**2)
        sobel_magnitude = cv2.convertScaleAbs(sobel_magnitude)


        hist_center_sobel = self.histogram_1d(sobel_magnitude, ellipMask)
        features.extend(hist_center_sobel)

        for (startX, endX, startY, endY) in segments:
            cornerMask = np.zeros(image.shape[:2], dtype="uint8")
            cv2.rectangle(cornerMask, (startX, startY), (endX, endY), 255, -1)
            cornerMask = cv2.subtract(cornerMask, ellipMask)
            hist_corner_sobel = self.histogram_1d(sobel_magnitude, cornerMask)
            features.extend(hist_corner_sobel)
            
        return features

    def histogram_3d(self, image, mask):
        hist = cv2.calcHist([image], [0, 1, 2], mask, self.color_bins, [0, 180, 0, 256, 0, 256])
        hist = cv2.normalize(hist, hist).flatten()
        return hist

    def histogram_1d(self, image, mask):
        hist = cv2.calcHist([image], [0], mask, [self.sobel_bins], [0, 256])
        hist = cv2.normalize(hist, hist).flatten()
        return hist


if __name__ == "__main__":
    dataset_path = r"CNN\Dataset\RelGAN"


    print("[INFO] Extracting features (Color + Sobel)...")
    descriptor = ImageDescriptor(color_bins=(8, 12, 3), sobel_bins=32)
    data = []
    labels = []

    for label in ["fake", "real"]:
        label_dir = os.path.join(dataset_path, label)
        
        if not os.path.isdir(label_dir):
            print(f"[WARNING] Directory not found, skipping: {label_dir}")
            continue

        image_files = [f for f in os.listdir(label_dir) if f.endswith('.png') or f.endswith('.jpg')]
        
        if not image_files:
            print(f"[WARNING] No images found in: {label_dir}")
            continue

        print(f"[INFO] Processing {len(image_files)} images from '{label}' directory...")
        for image_file in image_files:
            image_path = os.path.join(label_dir, image_file)
            image = cv2.imread(image_path)
            
            if image is None:
                print(f"[WARNING] Could not read image, skipping: {image_path}")
                continue

            features = descriptor.describe(image)
            data.append(features)
            labels.append(label)

    if not data:
        print("[ERROR] No data was extracted. Please check your dataset directory and image files.")
    else:
        print("[INFO] Splitting data into training and testing sets...")
        le = LabelEncoder()
        labels_encoded = le.fit_transform(labels)
        
        (trainData, testData, trainLabels, testLabels) = train_test_split(
            data, labels_encoded, test_size=0.20, random_state=42, stratify=labels_encoded)

        print("[INFO] Training SVM classifier...")
        model = SVC(kernel="poly", C=1.0, probability=True, random_state=42)
        model.fit(trainData, trainLabels)

        print("[INFO] Evaluating model...")
        predictions = model.predict(testData)
        print(classification_report(testLabels, predictions, target_names=le.classes_))

        print("[INFO] Generating ROC curve...")
        y_score = model.predict_proba(testData)[:, 1]
        fpr, tpr, _ = roc_curve(testLabels, y_score)
        roc_auc = auc(fpr, tpr)

        plt.figure()
        lw = 2
        plt.plot(fpr, tpr, color='darkorange', lw=lw, label='ROC curve (area = %0.2f)' % roc_auc)
        plt.plot([0, 1], [0, 1], color='navy', lw=lw, linestyle='--')
        plt.xlim([0.0, 1.0])
        plt.ylim([0.0, 1.05])
        plt.xlabel('False Positive Rate')
        plt.ylabel('True Positive Rate')
        plt.title('Receiver Operating Characteristic')
        plt.legend(loc="lower right")
        plt.show()
