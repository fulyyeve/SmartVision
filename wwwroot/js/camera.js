async function startCamera() {
    const video = document.getElementById('webcam');

    try {
        const stream = await navigator.mediaDevices.getUserMedia({ video: true });
        video.srcObject = stream;
    } catch (err) {
        console.error("Kameraya erişilemedi: ", err);
        alert("Kamera izni gerekli!");
    }
}

startCamera();