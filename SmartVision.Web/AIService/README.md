# SmartVision AI Service

This directory contains the AI / object-detection service used by the SmartVision project. The service is a small Flask application that runs a YOLOv8 model (via the ultralytics package) and exposes a single HTTP endpoint for image detection.

This README describes how to prepare and run the AI service locally and includes important notes for integrating it with the .NET web application in the repository.

---

## Table of contents

- Project overview
- Prerequisites
- Install and run (Python AI service)
- Configure YOLO weights
- .NET Web App integration notes
- API reference
- Troubleshooting
- License

---

## Project overview

The AI service accepts a base64-encoded image via HTTP POST, runs object detection using a YOLO model, and returns detected boxes, labels and confidences as JSON. The .NET web application (SmartVision.Web) captures camera frames in the browser and forwards them to this service. Detection results are displayed in the browser and logged to the local SQLite database.

## Prerequisites

- Python 3.8+ (3.10+ recommended)
- pip
- virtualenv (recommended)
- .NET 10 SDK (for the web app)
- (Optional) GPU with CUDA drivers + matching PyTorch build if you want GPU acceleration

Important Python packages used:
- flask
- flask-cors
- ultralytics
- numpy
- opencv-python-headless (or opencv-python)

## Install and run (Python AI service)

1. Open a terminal in the repository root or in `SmartVision.Web/AIService`.

2. Create and activate a virtual environment (PowerShell example):

```powershell
python -m venv .venv
.\.venv\Scripts\Activate.ps1
```

3. Install required packages:

```powershell
pip install --upgrade pip
pip install flask flask-cors ultralytics numpy opencv-python-headless
```

Note: ultralytics may require a compatible torch installation. For CPU-only usage you can install a CPU-only torch wheel. For GPU, follow the official PyTorch installation instructions matching your CUDA version.

4. Place or download the YOLO weights file `yolov8n.pt` in this folder or edit `Detect.py` to point to the correct model path. The sample code in this repository expects `yolov8n.pt` next to `Detect.py` by default.

5. Run the service:

```powershell
python Detect.py
```

By default the Flask app listens on `http://127.0.0.1:5001`.

## Configure YOLO weights

- If you do not have `yolov8n.pt` in the directory, download a pre-trained model from ultralytics or change the model path in `Detect.py` to a valid model checkpoint.
- For production or larger models choose an appropriate weight file (for example `yolov8s.pt`, `yolov8m.pt`, etc.).

## .NET Web App integration notes

- The web project (SmartVision.Web) sends POST requests to the AI service endpoint `/detect` with JSON payload `{ "image": "data:image/jpeg;base64,..." }`.
- In development the JavaScript expects the AI service to run at `http://127.0.0.1:5001/detect`. If you change host/port, update `wwwroot/js/Camera.js` accordingly.
- If your web app runs under HTTPS (https://localhost:...), browsers will block mixed content when the AI service is HTTP. To avoid this in development:
  - Run the web app on HTTP, or
  - Serve the AI service over HTTPS (configure Flask with TLS or place a reverse proxy), or
  - Use a local proxy that terminates HTTPS and forwards requests to the AI service.

- CORS: Detect.py includes flask-cors configuration, but ensure the web app origin is allowed if you change hosts/ports.

## API reference

POST /detect
- Content-Type: application/json
- Body: { "image": "data:image/jpeg;base64,<base64>" }
- Response (success):

```json
{
  "success": true,
  "detections": [
	{
	  "label": "person",
	  "confidence": 0.87,
	  "box": { "x1": 12.3, "y1": 45.6, "x2": 100.0, "y2": 250.4 }
	}
  ]
}
```

- Response (error): HTTP 4xx/5xx with JSON { "success": false, "error": "..." }

## Troubleshooting

- Slow inference on CPU: YOLOv8 models can be slow on CPU. Install and use a GPU-enabled PyTorch build for faster results.
- Model not found: Ensure the model file path passed to `YOLO(...)` in `Detect.py` points to a valid `.pt` file.
- CORS errors: Verify flask-cors is installed and the response includes the correct Access-Control-Allow-Origin headers. Update `CORS(app)` usage if you need to restrict origins.
- Mixed content blocked: See the HTTPS note in the integration section.

## Security and production

This AI service is provided as a development artifact. For production use you should:
- Harden the service (authentication, rate limiting)
- Serve using a production-grade WSGI server (gunicorn/uvicorn) behind a reverse proxy
- Use proper TLS/HTTPS configuration
- Validate and sanitize incoming requests and payload sizes

## License

This repository does not include a license file. Add a license if you intend to publish or share the project.

---

If you run into issues while following these steps, copy any error messages and open an issue in the repository or ask for help with the exact error text.