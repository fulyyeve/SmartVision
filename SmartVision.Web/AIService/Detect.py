from flask import Flask, request, jsonify
from flask_cors import CORS
import cv2
import numpy as np
import base64
from ultralytics import YOLO
 
app= Flask(__name__)
CORS(app)

model= YOLO("yolov8n.pt")

@app.route("/detect", methods=["POST"]) #API endpoint listening for POST requests
def detect():
    try:
        data= request.get_json()
        if 'image' not in data:
            return jsonify({"error": "No image provided"}), 400 #bad req if no loaded img

        image_data = data["image"].split(",")[1]
        decoded_data = base64.b64decode(image_data)
        np_data = np.frombuffer(decoded_data, np.uint8) #extracts the raw encoded data, decodes into bytes,  
        img = cv2.imdecode(np_data, cv2.IMREAD_COLOR)   #converts into a numpy arr, then reconstructs into img via OpenCV

        results = model(img) #pass to YOLO

        detections =[]
        for r in results:
            boxes = r.boxes
            for box in r.boxes:
                x1, y1, x2, y2 = box.xyxy[0].tolist()
                confidence = float(box.conf[0])     #lists every detected img with coordinates, 
                class_ID = int(box.cls[0])          #confidence(regarding the label),ID and label
                clas_Name = model.names[class_ID]

                detections.append({
                    "label": clas_Name,         #adds to the arr with the contents extracted
                    "confidence": confidence,
                    "box": {"x1": x1, "y1": y1, "x2": x2, "y2": y2}
                })

        return jsonify({"success": True,"detections": detections}), 200
    except Exception as e:
        return jsonify({'success': False, 'error': str(e)}), 500  #if img data couldnt be extracted gives an error

if __name__ == "__main__":
    app.run(port=5001, debug=True)
