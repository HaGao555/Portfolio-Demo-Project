const imageDiv = document.getElementById('imageDiv');
const fileInput = document.getElementById('fileInput');
const profileImage = document.getElementById('profileImage');

// เมื่อคลิกที่ div รูปภาพ ให้เปิด dialog เลือกรูป
imageDiv.addEventListener('click', () => {
    fileInput.click();
});

// เมื่อเลือกรูปภาพ ให้แสดงรูปนั้นแทนที่รูปเดิม
fileInput.addEventListener('change', event => {
    const file = event.target.files[0];
    if (file) {
        const reader = new FileReader();
        reader.onload = e => {
            profileImage.src = e.target.result;
        };
        reader.readAsDataURL(file);
    }
});