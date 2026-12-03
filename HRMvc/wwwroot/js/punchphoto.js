window.PunchPhoto = (function () {
    let stream = null;

    function cameraError(e) {
        const n = e && e.name;
        if (n === 'Timeout' || n === 'NotReadableError' || n === 'TrackStartError')
            return 'The camera is not responding. It may be in use by another app (Zoom, Messenger, Teams) or another browser tab. Close it and try again.';
        if (n === 'NotAllowedError' || n === 'PermissionDeniedError' || n === 'SecurityError')
            return 'Camera access is blocked. Allow the camera for this site in the browser, and in Windows Settings > Privacy > Camera.';
        if (n === 'NotFoundError' || n === 'DevicesNotFoundError' || n === 'OverconstrainedError')
            return 'No camera was found on this device.';
        return 'Unable to start the camera: ' + (e && e.message ? e.message : e);
    }

    function stop() {
        if (stream) { stream.getTracks().forEach(t => t.stop()); stream = null; }
    }

    async function start(videoId) {
        try {
            if (!navigator.mediaDevices || !navigator.mediaDevices.getUserMedia)
                return 'The camera needs a secure (https) page.';
            stop();
            let timedOut = false;
            const media = navigator.mediaDevices.getUserMedia({ video: { facingMode: 'user', width: { ideal: 640 }, height: { ideal: 480 } }, audio: false });
            media.then(s => { if (timedOut) s.getTracks().forEach(t => t.stop()); }, () => { });
            const wait = new Promise((_, rej) => setTimeout(() => { timedOut = true; rej({ name: 'Timeout' }); }, 10000));
            stream = await Promise.race([media, wait]);
            const v = document.getElementById(videoId);
            v.srcObject = stream;
            await v.play();
            return '';
        } catch (e) {
            stop();
            return cameraError(e);
        }
    }

    // -- returns a jpeg data url of the current frame (max 480 px wide) --
    function snap(videoId) {
        const v = document.getElementById(videoId);
        if (!v || !v.videoWidth) return '';
        const w = Math.min(480, v.videoWidth), h = Math.round(v.videoHeight * w / v.videoWidth);
        const c = document.createElement('canvas');
        c.width = w; c.height = h;
        c.getContext('2d').drawImage(v, 0, 0, w, h);
        return c.toDataURL('image/jpeg', 0.7);
    }

    return { start, stop, snap };
})();
