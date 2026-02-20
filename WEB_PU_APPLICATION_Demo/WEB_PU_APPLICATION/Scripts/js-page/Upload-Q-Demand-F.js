$('#btn_upload_q_demand_f').click(function () {
    showLoader();
    sendFileUpload(urlUpload_Q_Demand_F);
});

async function sendFileUpload(urlUpload_Q_Demand_F) {

    let file = DZ_Q_Demand_F.getAcceptedFiles()[0];
    if (!file) {
        Swal.fire({
            icon: 'warning',
            title: 'เกิดข้อผิดพลาด',
            text: 'กรุณาแนบไฟล์',
            confirmButtonText: 'ตกลง'
        });
        hideLoader();
        return;
    }

    let formData = new FormData();
    formData.append("file", file);

    const url = urlUpload_Q_Demand_F;
    let token = localStorage.getItem("authToken");

    try {
        // 🧩 เปลี่ยน $.ajax เป็น Promise เพื่อให้ await ได้
        const response = await new Promise((resolve, reject) => {
            $.ajax({
                url: url,
                type: "POST",
                data: formData,
                processData: false,
                contentType: false,
                headers: { "Authorization": "Bearer " + token },
                success: resolve,
                error: reject
            });
        });

        if (response && response.success) {

            Swal.fire({
                icon: 'success',
                title: 'สำเร็จ',
                text: 'อัพโหลดข้อมูลสำเร็จ',
                confirmButtonText: 'ตกลง'
            });

        } else {
            Swal.fire({
                icon: 'error',
                title: 'ล้มเหลว',
                text: response.message || 'ไม่สามารถอ่านไฟล์ได้',
                confirmButtonText: 'ตกลง'
            });
        }

    } catch (err) {
        console.error(err);
        Swal.fire({
            icon: 'error',
            title: 'ล้มเหลว',
            text: 'ไม่สามารถอ่านไฟล์ได้',
            confirmButtonText: 'ตกลง'
        });
    } finally {
        hideLoader();
    }
}