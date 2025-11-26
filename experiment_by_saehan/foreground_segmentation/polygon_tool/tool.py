
import cv2
import numpy as np
import os
import glob

def draw_polygon(event, x, y, flags, param):
    global points, img, next_image_flag

    if event == cv2.EVENT_LBUTTONDOWN:
        points.append((x, y))
        cv2.circle(img, (x, y), 3, (0, 0, 255), -1)

    elif event == cv2.EVENT_RBUTTONDOWN:  # 오른쪽 클릭 시 polygon 완성 or 전체 투명 저장
        h, w = img.shape[:2]
        rgba = np.zeros((h, w, 4), dtype=np.uint8)

        if len(points) > 2:
            # polygon mask 생성
            pts = np.array(points, np.int32).reshape((-1, 1, 2))
            mask = np.zeros((h, w), dtype=np.uint8)
            cv2.fillPoly(mask, [pts], 255)

            # 폴리곤 내부만 검정색, 나머지 투명
            rgba[mask == 255, 0:3] = (0, 0, 0)
            rgba[mask == 255, 3] = 255
        else:
            # 아무 점도 안 찍은 상태면 전체 투명으로 저장
            rgba[:, :, 3] = 0

        # 저장 폴더 없으면 생성
        os.makedirs("./datasets_polygon", exist_ok=True)
        save_path = f"./datasets_polygon/{image_name}_polygon.png"
        cv2.imwrite(save_path, rgba)
        print(f"✅ {save_path} 저장 완료")

        points.clear()

        # 다음 이미지로 넘어가기 플래그
        next_image_flag = True


if __name__ == '__main__':

    for i in range(1, 20):
        image_name = f'smoke ({i})'
        img = cv2.imread(f"./datasets/{image_name}.png")

        # 🔍 datasets_polygon 안에 image_name이 포함된 파일이 이미 있으면 스킵
        existing_files = glob.glob(f"./datasets_polygon/*{image_name}*")
        if existing_files:
            print(f"⏭️ {image_name} 관련 파일 이미 존재 → 스킵")
            continue

        if img is None:
            print(f"⚠️ 이미지 {image_name}.png 없음, 스킵")
            continue

        points = []
        next_image_flag = False

        cv2.namedWindow("image")
        cv2.setMouseCallback("image", draw_polygon)

        print(f"➡️ {image_name}.png 작업 중... (좌클릭: 점 추가 / 우클릭: 저장 및 다음)")

        while True:
            cv2.imshow("image", img)
            cv2.waitKey(1)
            if next_image_flag:  # 우클릭 시 다음 이미지로 이동
                break

            key = cv2.waitKey(1) & 0xFF
            if key == 27:  # ESC 종료
                break

        cv2.destroyAllWindows()

    print("🎉 모든 이미지 작업 완료!")




# import cv2
# import numpy as np
# import matplotlib.pyplot as plt


# def draw_polygon(event, x, y, flags, param):
#     global points, img, result

#     if event == cv2.EVENT_LBUTTONDOWN:
#         points.append((x, y))
#         cv2.circle(img, (x, y), 3, (0, 0, 255), -1)

#     elif event == cv2.EVENT_RBUTTONDOWN:  # 오른쪽 클릭 시 polygon 완성
#         if len(points) > 2:
#             pts = np.array(points, np.int32)
#             pts = pts.reshape((-1, 1, 2))

#             # polygon mask 생성
#             mask = np.zeros_like(img[:, :, 0])
#             cv2.fillPoly(mask, [pts], 255)

#             # --- 폴리곤 내부만 검정, 외부 투명 ---
#             rgba = np.zeros((img.shape[0], img.shape[1], 4), dtype=np.uint8)
#             rgba[mask == 255, 0:3] = (0, 0, 0)
#             rgba[mask == 255, 3] = 255  # 알파 채널 적용
#             # --- 파일로 저장 ---
#             cv2.imwrite(f"./datasets_polygon/{image_name}_polygon.png", rgba)
#             print(f"✅ ./datasets_polygon/{image_name}_polygon.png 저장 완료")

#         points = []


# if __name__ == '__main__':

#     for i in range(1, 20):
#         image_name = f'smoke ({i})'
#         img = cv2.imread(f"./datasets/{image_name}.png")

#         # 검은색 이미지로 초기화
#         clone = img.copy()

#         points = []
#         result = None  # 나중에 저장용

#         cv2.namedWindow("image")
#         cv2.setMouseCallback("image", draw_polygon)

#         while True:
#             cv2.imshow("image", img)
#             key = cv2.waitKey(1) & 0xFF
#             if key == 27:  # ESC 종료
#                 break

#         cv2.destroyAllWindows()







# import cv2
# import numpy as np
# import os

# def draw_polygon(event, x, y, flags, param):
#     global points, img, result

#     if event == cv2.EVENT_LBUTTONDOWN:
#         points.append((x, y))
#         cv2.circle(img, (x, y), 3, (0, 0, 255), -1)

#     elif event == cv2.EVENT_RBUTTONDOWN:  # 오른쪽 클릭 시 polygon 완성 or 전체 투명 저장
#         h, w = img.shape[:2]
#         rgba = np.zeros((h, w, 4), dtype=np.uint8)

#         if len(points) > 2:
#             # polygon mask 생성
#             pts = np.array(points, np.int32).reshape((-1, 1, 2))
#             mask = np.zeros((h, w), dtype=np.uint8)
#             cv2.fillPoly(mask, [pts], 255)

#             # 폴리곤 내부만 검정색, 나머지 투명
#             rgba[mask == 255, 0:3] = (0, 0, 0)
#             rgba[mask == 255, 3] = 255  # 알파 채널
#         else:
#             # 아무 점도 안 찍은 상태면 전체 투명으로 저장
#             rgba[:, :, 3] = 0  # 알파 0으로 전체 투명

#         # 저장 폴더 없으면 생성
#         os.makedirs("./datasets_polygon", exist_ok=True)

#         # 파일 저장
#         save_path = f"./datasets_polygon/{image_name}_polygon.png"
#         cv2.imwrite(save_path, rgba)
#         print(f"✅ {save_path} 저장 완료")

#         points.clear()


# if __name__ == '__main__':

#     for i in range(1, 20):
#         image_name = f'smoke ({i})'
#         img = cv2.imread(f"./datasets/{image_name}.png")

#         if img is None:
#             print(f"⚠️ 이미지 {image_name}.png 없음, 스킵")
#             continue

#         points = []
#         result = None

#         cv2.namedWindow("image")
#         cv2.setMouseCallback("image", draw_polygon)

#         while True:
#             cv2.imshow("image", img)
#             key = cv2.waitKey(1) & 0xFF
#             if key == 27:  # ESC 종료
#                 break

#         cv2.destroyAllWindows()

