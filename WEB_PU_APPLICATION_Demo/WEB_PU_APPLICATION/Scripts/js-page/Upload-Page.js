Dropzone.autoDiscover = false;
let DZ_Q_Demand_F;

$(document).ready(function () {
    load_page();
    DZ_Q_Demand_F = initCustomDropzone("#dropzone_upload_q_demand_f");
})

async function load_page() {

    try {

        await LoadUploadList();

    } catch (ex) {

    } finally {

    }
}

function LoadUploadList() {



}

// ---------- search_report ---------- //

document.getElementById("search_upload").addEventListener("input", function () {
    const search = this.value.toLowerCase().trim();
    const blocks = document.querySelectorAll(".searchable-block");

    blocks.forEach(block => {
        const text = block.textContent.toLowerCase();
        if (text.includes(search)) {
            block.style.display = "";
        } else {
            block.style.display = "none";
        }
    });
});

function initCustomDropzone(selector) {
    // ถ้ามี instance อยู่แล้ว ให้คืนค่าเดิม
    if (DZ_Q_Demand_F) return DZ_Q_Demand_F;

    DZ_Q_Demand_F = new Dropzone(selector, {
        url: "Upload_Q_Demand_F",
        autoProcessQueue: false,
        maxFiles: 1,
        acceptedFiles: ".xlsm,.xlsx,.xls,.csv",
        addRemoveLinks: true,
        dictDefaultMessage: "ลากไฟล์มาวางที่นี่ หรือคลิกเพื่อเลือกไฟล์",

        init: function () {
            this.on("removedfile", function (file) {
                $('#h_dropzone').show();
                $('#p_dropzone').show();
            });

            this.on("addedfile", function (file) {
                if (file.name.endsWith(".xls") || file.name.endsWith(".xlsx") || file.name.endsWith(".xlsm") || file.name.endsWith(".csv")) {
                    this.emit("thumbnail", file, "/WEB_PU_APPLICATION/assets/pages/img/excel-50-color.png");
                    $('#h_dropzone').hide();
                    $('#p_dropzone').hide();
                }
            });

            this.on("success", function (file, response) {
                // ใช้การส่ง Ajax แทน
            });

            this.on("error", function (file, errorMessage, xhr) {
                let msg = errorMessage;

                if (xhr && xhr.responseText) {
                    try {
                        const response = JSON.parse(xhr.responseText);
                        if (response.message) msg = response.message;
                    } catch (e) { }
                }

                this.removeFile(file);

                if (file.name.endsWith(".xls") || file.name.endsWith(".xlsx") || file.name.endsWith(".xlsm") || file.name.endsWith(".csv")) {
                    Swal.fire({
                        icon: 'error',
                        title: 'ล้มเหลว',
                        text: 'ไม่สามารถจัดทำรายงานได้ ' + msg,
                        confirmButtonText: 'ตกลง'
                    });
                } else {
                    Swal.fire({
                        icon: 'warning',
                        title: 'เกิดข้อผิดพลาด',
                        text: 'กรุณาแนบไฟล์ เฉพาะไฟล์ Excel',
                        confirmButtonText: 'ตกลง'
                    });
                }
                hideLoader();
            });
        }
    });

    return DZ_Q_Demand_F;
}