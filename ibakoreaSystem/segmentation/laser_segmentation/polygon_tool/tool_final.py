import cv2
import numpy as np
import os
import glob

# 주의 jpg나 jpeg는 압축형식이기 때문에, 4번째 채널이 저장이 안됨. 주의해서 사용할 것.

def draw_polygon(event, x, y, flags, param):
    global points, img_display, polygons

    if event == cv2.EVENT_LBUTTONDOWN:
        points.append((x, y))
        cv2.circle(img_display, (x, y), 3, (0, 0, 255), -1)

    elif event == cv2.EVENT_RBUTTONDOWN:  # 오른쪽 클릭 시 현재 polygon 확정
        if len(points) > 2:
            polygons.append(points.copy())
            cv2.polylines(img_display, [np.array(points, np.int32)], True, (0, 255, 0), 2)
            print(f"✅ 폴리곤 {len(polygons)}개 확정")
        else:
            print("⚠️ 최소 3개의 점이 필요합니다.")
        points.clear()


if __name__ == '__main__':
    train_dataset_dir = rf"C:\dinov3\ibakoreaSystem\segmentation\laser_segmentation\dataset\train_dataset"
    label_dataset_dir = rf"C:\dinov3\ibakoreaSystem\segmentation\laser_segmentation\dataset\label_dataset"
    os.makedirs(label_dataset_dir, exist_ok=True)

    image_files = [f for f in os.listdir(train_dataset_dir)
                   if f.lower().endswith(('.png', '.bmp'))]

    for image_file in sorted(image_files):
        image_name = os.path.splitext(image_file)[0]
        img_path = os.path.join(train_dataset_dir, image_file)
        img = cv2.imread(img_path)

        if img is None:
            print(f"⚠️ 이미지 {image_file} 없음, 스킵")
            continue

        # 라벨 파일 이미 존재하면 스킵
        image_name = os.path.splitext(image_file)[0]

        # 🔹 label_dataset_dir 내부의 파일 이름(확장자 제외)을 미리 수집
        existing_labels = {os.path.splitext(f)[0] for f in os.listdir(label_dataset_dir)}

        if image_name in existing_labels:
            print(f"⏭️ {image_name} 관련 파일 이미 존재 → 스킵")
            continue

        polygons = []
        points = []
        img_display = img.copy()

        cv2.namedWindow("image")
        cv2.setMouseCallback("image", draw_polygon)

        print(f"➡️ {image_file} 작업 중... (좌클릭: 점 추가 / 우클릭: 폴리곤 확정 / N: 다음 / ESC: 종료)")

        while True:
            cv2.imshow("image", img_display)
            key = cv2.waitKey(1) & 0xFF

            if key == 27:  # ESC
                cv2.destroyAllWindows()
                exit()

            elif key == ord('n'):  # 다음 이미지로 이동
                h, w = img.shape[:2]
                rgba = np.zeros((h, w, 4), dtype=np.uint8)

                for poly in polygons:
                    pts = np.array(poly, np.int32).reshape((-1, 1, 2))
                    mask = np.zeros((h, w), dtype=np.uint8)
                    cv2.fillPoly(mask, [pts], 255)
                    rgba[mask == 255, 0:3] = (0, 0, 0)
                    rgba[mask == 255, 3] = 255

                # 🔹 저장 파일 확장자를 강제로 PNG로 지정
                save_path = os.path.join(label_dataset_dir, f"{image_name}.png")
                cv2.imwrite(save_path, rgba)
                print(f"💾 {save_path} 저장 완료 (총 {len(polygons)}개 폴리곤)")
                break


        cv2.destroyAllWindows()

    print("🎉 모든 이미지 작업 완료!")
