const videoElement = document.getElementById('videoElement');
const overlayCanvas = document.getElementById('overlayCanvas');
const captureCanvas = document.getElementById('captureCanvas');
const btnDetect = document.getElementById('btnDetect');
const overlayContext = overlayCanvas.getContext('2d');
const captureContext = captureCanvas.getContext('2d');

let isDetecting = false;
let detectionInterval;
let recentDetections = {}; // stores recent detections for log history

async function startCamera() {
    try {
        const stream = await navigator.mediaDevices.getUserMedia({ video: true });
        videoElement.srcObject = stream;
    } catch (error) {
        console.error("Camera error:", error);
        alert("Error accessing camera: " + error.message);  //if user denies camera access (or a prob occurs while accessing), shows an alert
    }
}

async function detectObjects() {
    captureContext.drawImage(videoElement, 0, 0, captureCanvas.width, captureCanvas.height); //draw the current frame from user cam to captureCanvas

    const base64Image = captureCanvas.toDataURL('image/jpeg'); //converts the frame to base64 string

    try {
        const response = await fetch('http://127.0.0.1:5001/detect', { //sends the img to detection API
            method: 'POST',
            headers: { 'Content-Type': 'application/json'},         
            body: JSON.stringify({ image: base64Image })
        });

        const result = await response.json(); //json response from det aPI

        if (result.success) {
            drawBoxes(result.detections); // draws the baxes on the canvas
            if (result.detections.length > 0) { //if detection, saves to db for log history
                saveToDatabase(result.detections);
            }
        } else {
            console.error("Detection error:", result.error); //error from det API
        }
    } catch (error) {
        console.error("Fetch error:", error);       //error from fetch req to det API
    }
}

function drawBoxes(detections) {
    overlayContext.clearRect(0, 0, overlayCanvas.width, overlayCanvas.height);  //clear canvas predraw

    detections.forEach(detection => {
        var boxColor;

        if (detection.confidence < 0.5) {
            boxColor = "yellow";
        } else if (detection.confidence < 0.85) {
            boxColor = "orange";
        } else {
            boxColor = "red";
        }

        const { x1, y1, x2, y2 } = detection.box;
        const width = x2 - x1;                      //calculates coordinates for the box 
        const height = y2 - y1;

        overlayContext.strokeStyle = boxColor;
        overlayContext.lineWidth = 3;                           //box color and width
        overlayContext.strokeRect(x1, y1, width, height); 

        overlayContext.fillStyle = boxColor;
        overlayContext.fillRect(x1, y1 - 20, width, 20);        //text box(label+confidence) over the img box

        overlayContext.fillStyle = 'white';
        overlayContext.font = '16px Arial';            //text color, font and the text itself (label + confidence %)
        overlayContext.fillText(`${detection.label} (${Math.round(detection.confidence * 100)}%)`, x1 + 5, y1 - 5); 
    });
}

btnDetect.addEventListener('click', () => {
    if (!isDetecting) {
        isDetecting = true;
        btnDetect.innerText = 'Stop Analysis';          //color toggle when the btn is clicked for analysis events
        btnDetect.style.backgroundColor = '#dc3545'; 
        btnDetect.style.color = 'white';

        detectionInterval = setInterval(detectObjects, 1000);
    } else {
        isDetecting = false;
        btnDetect.innerText = 'Start AI Analysis';
        btnDetect.style.backgroundColor = '#4a148c';        
        btnDetect.style.color = 'white';

        clearInterval(detectionInterval);
        overlayContext.clearRect(0, 0, overlayCanvas.width, overlayCanvas.height);
    }
});

startCamera();

async function saveToDatabase(detections) { 
    const now = Date.now();
    const expiration = 30000; //waits 30 seconds for a resave of the same detection
    const newDetections = [];

    detections.forEach(d => {
        const lastSave = recentDetections[d.label];

        if (!lastSave || now - lastSave > expiration) {
            newDetections.push({ label: d.label, confidence: d.confidence });

            recentDetections[d.label] = now; //update the last save time for this label
        }
    });

    if (newDetections.length == 0) { return; } // if no new detections, don't interrupt the db

    try {
        const response = await fetch('/Camera/LogDetection', {
            method: 'POST',
            headers: {                              //send to controller for saving
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(newDetections)
        });

        const result = await response.json();
        if (result.success) {
            console.log("Memory saved:", result.message);  //log success
        }
    } catch (err) {
        console.error("Failed to save log to DB:", err); //error if failed to save
    }
}