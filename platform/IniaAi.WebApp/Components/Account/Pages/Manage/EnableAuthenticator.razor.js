// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
﻿export function onLoad() {
    const uri = document.getElementById('qrCodeData').getAttribute('data-url');
    new QRCode(document.getElementById('qrCode'), uri);
}
