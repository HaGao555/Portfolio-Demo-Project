Dropzone.autoDiscover = false;

let myDropzone;
let currentAction = null;

$(document).ready(function () {

    setCurrentMonth();
    API_CallExchangeRate('USD');
    myDropzone = initCustomDropzone("#dropzone_Budget_Request");

    // ปุ่มอ่าน
    $('#btnRead').click(function () {
        showLoader();
        currentAction = "read";
        sendFileRead(urlRead_Budget_Request);
    });

    // ปุ่ม export

    $('#btnExportTabelByVendor').click(async function () {
        $('#MD_ExportReportByVendor').modal('show');
    });

    $(`#btnExportMD,#btnExport`).click(async function () {

        var id = $(this).attr('id');

        if (id == 'btnExport') {
            ListVendorSelected = [];
        }

        showLoader();
        currentAction = "export";
        await sendFileExport(urlExport_Budget_Request);
    });

    $('#cover_month').change(function () {
        let val = parseInt($(this).val(), 10);
        if (isNaN(val) || val < 1) {
            $(this).val(1);
        }
    });

    $('#Currency_Type').change(async function () {

        var currency_type = $(this).val();
        await API_CallExchangeRate(currency_type);

    });

    //$('#Exchange_Rate').keyup(async function (event) {

    //    CalculateExchangeRate((localStorage.getItem('Exchange_Thai_Rate') || 0));

    //});


});


async function API_CallExchangeRate(currency_type) {

    // API FORM https://app.exchangerate-api.com/dashboard
    // เอา api key จาก Web นี้

    var p_currency_type = currency_type;

    if (!p_currency_type) {
        p_currency_type = 'THB';
    }

    try {
        const response = await fetch(`https://v6.exchangerate-api.com/v6/ca61f6c32de027b4ee179bce/latest/${p_currency_type}`);
        const data = await response.json();

        if (data.result === 'success') {
            //console.log('อัตราแลกเปลี่ยนจาก USD:', data.conversion_rates);

            const thai_rate = data.conversion_rates['THB'];
            const rate = data.conversion_rates[data.base_code];
            await ExsampleExchangeRate(thai_rate, data.base_code);

            localStorage.setItem('Exchange_Rate', rate);
            localStorage.setItem('Exchange_Type', data.base_code);
            localStorage.setItem('Exchange_Thai_Rate', thai_rate);

            //await CalculateExchangeRate(thai_rate);

        } else {
            Swal.fire({
                icon: 'error',
                title: 'ล้มเหลว',
                text: response.message || 'ไม่สามารถดึงข้อมูลอัตราแลกเปลี่ยนได้',
                confirmButtonText: 'ตกลง'
            });
        }
    } catch (error) {
        Swal.fire({
            icon: 'error',
            title: 'ล้มเหลว',
            text: error || 'เกิดข้อผิดพลาด',
            confirmButtonText: 'ตกลง'
        });
    } finally {
        
    }
}


async function ExsampleExchangeRate(thai_rate, base_code) {

    if (thai_rate !== undefined) {

        $('#HeaderTextExchangeRate').html(
            `อัตราแลกเปลี่ยน ( ${base_code} )`
        );

        $('#exchange_text').html(
            ' ≈ ' +
            `<span data-counter="counterup" data-value="${thai_rate.toFixed(2)}" style="color:red; font-weight:bold;">${thai_rate.toFixed(2)}</span> ` +
            '<span style="color:green; font-weight:bold;">THB</span>'
        );

        if (typeof $.fn.counterUp === 'function') {
            $('[data-counter="counterup"]').counterUp({
                delay: 10,
                time: 1000
            });
        }

    } else {
        $('#exchange_text').text('ไม่พบอัตราแลกเปลี่ยนสำหรับ ' + base_code);
    }

}

//async function CalculateExchangeRate(rate) {

//    var Exchange_Rate_Value = $('#Exchange_Rate').val();
//    var exchangeValue = parseFloat(Exchange_Rate_Value);
//    var exchangeRate = parseFloat(rate);

//    var finalRate = exchangeRate * exchangeValue;
//    //console.log('อัตราแลกเปลี่ยนที่คำนวณได้:', finalRate);

//    var $rateEl = $('#RateText');
//    $rateEl.text(finalRate.toFixed(2));
//    $rateEl.attr('data-value', finalRate.toFixed(2));

//    if (typeof $.fn.counterUp === 'function') {
//        $('[data-counter="counterup"]').counterUp({
//            delay: 10,   // หน่วงระหว่างแต่ละเลข (มิลลิวินาที)
//            time: 1000   // เวลารวมของการวิ่ง (1 วินาที)
//        });
//    }

//}

async function sendFileRead(urlRead_Budget_Request) {

    let file = myDropzone.getAcceptedFiles()[0];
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

    let start_month = $('#start_month').val();
    let cover_month = $('#cover_month').val();

    let new_file_name = $('#new_name_report').val() || '';
    let file_revision = $('#new_revision_report').val() || 0;
    let file_note = $('#note_report').val() || '';

    let save_status = $('#btnSaveReport').attr('active') === 'true' ? 'Y' : 'N';
    let load_status = $('#btnLoadReport').attr('active') === 'true' ? 'Y' : 'N';

    let token = localStorage.getItem("authToken");

    let formData = new FormData();
    formData.append("file", file);
    formData.append("start_month", start_month);
    formData.append("cover_month", cover_month);
    formData.append("save_status", save_status);
    formData.append("load_status", load_status);
    formData.append("new_file_name", new_file_name);
    formData.append("file_revision", file_revision);
    formData.append("file_note", file_note);

    const url = urlRead_Budget_Request;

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

        if (currentAction === "read") {
            if (response && response.success) {

                if (response.FileInfo && response.FileInfo.FileId) {

                    await GetDataListRefresh(response.FileInfo.FileId);

                } else {

                    var Base64_DataList = response.DataList || [];

                    var compressedData = base64ToUint8Array(Base64_DataList);

                    var jsonString = pako.ungzip(compressedData, { to: 'string' });

                    DataList = JSON.parse(jsonString);

                    if (DataList.length > 0) {
                        GetListDDLVendor(DataList);
                        GetListDDLCoverMonth();
                    }
                    Binding_Cycle_ListTable(DataList);
                }

            } else {
                Swal.fire({
                    icon: 'error',
                    title: 'ล้มเหลว',
                    text: response.message || 'ไม่สามารถอ่านไฟล์ได้',
                    confirmButtonText: 'ตกลง'
                });
            }

            $('#plan_main_div').css('display', 'flex');
            $('#plan_detail_div').css('display', 'flex');

        } else {
            Swal.fire({
                icon: 'error',
                title: 'ล้มเหลว',
                text: `ไม่สามารถเปิดไฟล์ได้ เนื่องจาก ${response.message}`,
                confirmButtonText: 'ตกลง'
            });
        }

        if ($('#btnSaveReport').attr('active') === 'true') {
            $('#btnSaveReport').click();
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

function base64ToUint8Array(base64) {
    var raw = atob(base64);
    var array = new Uint8Array(raw.length);
    for (var i = 0; i < raw.length; i++) {
        array[i] = raw.charCodeAt(i);
    }
    return array;
}


async function sendFileExport(urlExport_Budget_Request) {
    let file = myDropzone.getAcceptedFiles()[0];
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

    if (DataList.length === 0) {
        Swal.fire({
            icon: 'warning',
            title: 'เกิดข้อผิดพลาด',
            text: 'ไม่พบข้อมูล',
            confirmButtonText: 'ตกลง'
        });
        hideLoader();
        return;
    }

    try {

        showLoader(); // แสดง loader

        let start_month = $('#start_month').val();
        let cover_month = $('#cover_month').val();
        let Exchange_Rate = ($('#Currency_Type_Input').val() || 0); //(localStorage.getItem('Exchange_Thai_Rate') || 0);
        let Exchange_Type = (localStorage.getItem('Exchange_Type') || 0);

        let formData = new FormData();
        formData.append("file", file);
        formData.append("DataList", JSON.stringify(DataList));
        //formData.append("DataList", encodeURIComponent(JSON.stringify(DataList)));
        formData.append("ListVendorSelected", JSON.stringify(ListVendorSelected));
        formData.append("start_month", start_month);
        formData.append("cover_month", cover_month);
        formData.append("Exchange_Rate", Exchange_Rate);
        formData.append("Exchange_Type", Exchange_Type);

        const response = await fetch(urlExport_Budget_Request, {
            method: 'POST',
            body: formData
        });

        if (!response.ok) {
            const errorText = await response.text();  // อ่านข้อความจาก body
            throw new Error(errorText);
        }

        // อ่าน response เป็น blob
        const blob = await response.blob();

        // กำหนดชื่อไฟล์เริ่มต้น
        let filename = "Plan.xlsx";
        const disposition = response.headers.get('Content-Disposition');
        if (disposition && disposition.includes('filename=')) {
            filename = disposition.split('filename=')[1].replace(/"/g, '');
        }

        // สร้าง URL สำหรับดาวน์โหลด
        const blobUrl = window.URL.createObjectURL(blob);

        // สร้าง <a> ชั่วคราวเพื่อ trigger download
        const link = document.createElement('a');
        link.href = blobUrl;
        link.download = filename;
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);

        // ปล่อย memory ของ blobUrl
        window.URL.revokeObjectURL(blobUrl);

        hideLoader(); // ซ่อน loader

    } catch (err) {
        Swal.fire({
            icon: 'error',
            title: 'ล้มเหลว',
            text: err.message,
            confirmButtonText: 'ตกลง'
        });
        hideLoader();
    }
}


function setCurrentMonth() {
    let date = new Date();

    let year = date.getFullYear();
    let month = (date.getMonth() + 1).toString().padStart(2, '0'); // "01".."12"

    // Set value as "YYYY-MM"
    $('#start_month').val(`${year}-${month}`);
}

function initCustomDropzone(selector) {
    // ถ้ามี instance อยู่แล้ว ให้คืนค่าเดิม
    if (myDropzone) return myDropzone;

    myDropzone = new Dropzone(selector, {
        url: "PageReportBudgetRequest",
        autoProcessQueue: false,
        maxFiles: 1,
        acceptedFiles: ".xlsm,.xlsx,.xls",
        addRemoveLinks: true,
        dictDefaultMessage: "ลากไฟล์มาวางที่นี่ หรือคลิกเพื่อเลือกไฟล์",

        init: function () {
            this.on("removedfile", function (file) {
                $('#h_dropzone').show();
                $('#p_dropzone').show();
                $('#plan_main_div').css('display', 'none');
                $('#plan_detail_div').css('display', 'none');
                DataList = [];
            });

            this.on("addedfile", function (file) {
                if (file.name.endsWith(".xls") || file.name.endsWith(".xlsx") || file.name.endsWith(".xlsm")) {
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

                if (file.name.endsWith(".xls") || file.name.endsWith(".xlsx") || file.name.endsWith(".xlsm")) {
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

    return myDropzone;
}

//function initCustomDropzone(selector) {

//    return new Dropzone(selector, {
//        url: "PageReportBudgetRequest",
//        autoProcessQueue: false,
//        maxFiles: 1,
//        acceptedFiles: ".xlsm,.xlsx,.xls",
//        addRemoveLinks: true,
//        dictDefaultMessage: "ลากไฟล์มาวางที่นี่ หรือคลิกเพื่อเลือกไฟล์",

//        init: function () {

//            this.on("removedfile", function (file) {
//                $('#h_dropzone').show();
//                $('#p_dropzone').show();
//                $('#plan_main_div').css('display', 'none');
//                DataList = [];
//            });

//            this.on("addedfile", function (file) {
//                if (file.name.endsWith(".xls") || file.name.endsWith(".xlsx") || file.name.endsWith(".xlsm")) {
//                    this.emit("thumbnail", file, "/WEB_PU_APPLICATION/assets/pages/img/excel-50-color.png");
//                    $('#h_dropzone').hide();
//                    $('#p_dropzone').hide();
//                }
//            });

//            this.on("success", function (file, response) {

//                // ใช้การส่ง Ajax แทน

//            });

//            this.on("error", function (file, errorMessage, xhr) {
//                let msg = errorMessage;

//                if (xhr && xhr.responseText) {
//                    try {
//                        const response = JSON.parse(xhr.responseText);
//                        if (response.message) {
//                            msg = response.message;
//                        }
//                    } catch (e) { }
//                }

//                this.removeFile(file);

//                if (file.name.endsWith(".xls") || file.name.endsWith(".xlsx") || file.name.endsWith(".xlsm")) {
//                    Swal.fire({
//                        icon: 'error',
//                        title: 'ล้มเหลว',
//                        text: 'ไม่สามารถจัดทำรายงานได้ ' + msg,
//                        confirmButtonText: 'ตกลง'
//                    });
//                } else {
//                    Swal.fire({
//                        icon: 'warning',
//                        title: 'เกิดข้อผิดพลาด',
//                        text: 'กรุณาแนบไฟล์ เฉพาะไฟล์ Excel',
//                        confirmButtonText: 'ตกลง'
//                    });
//                }
//                hideLoader();
//            });
//        }
//    });
//}

var DataList = [];


function Binding_Cycle_ListTable() {
    var tableId = "#table_OCK_plan";

    // ล้าง DataTable เก่า
    if ($.fn.DataTable.isDataTable(tableId)) {
        $(tableId).DataTable().clear().destroy();
    }

    $(tableId + " thead").empty();

    var columns = [
        { title: "No.", className: "text-center th-no" },
        { title: "Status", className: "text-center th-status" },
        { title: "P/N", className: "th-pn" },
        { title: "Description", className: "th-desc" },
        { title: "Spec No", className: "th-desc" },
        { title: "CYCLE", className: "th-cycle" },
        { title: "Del. Pattern", className: "th-detail" }
    ];

    if (DataList.length > 0) {
        var engShortMonth = ["Jan", "Feb", "Mar", "Apr", "May", "Jun",
            "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];

        DataList[0].Cover.forEach(c => {
            let monthName = engShortMonth[new Date(c).getMonth()];
            columns.push({ title: `Cover ${monthName}`, className: "th-cover text-center" });
        });

        columns.push({ title: "VDR", className: "th-vdr" });
    }

    var table = $(tableId).DataTable({
        paging: true,
        searching: true,
        ordering: true,
        columns: columns,
        createdRow: function (row) {
            $(row).find('td:eq(1)').css({
                display: 'flex',
                alignItems: 'center',
                justifyContent: 'center'
            });
        },
        language: {
            search: "ค้นหา:",
            lengthMenu: "แสดง _MENU_ แถว",
            info: "แสดง _START_ ถึง _END_ จาก _TOTAL_ แถว",
            infoEmpty: "ไม่มีข้อมูล",
            infoFiltered: "(กรองจาก _MAX_ แถวทั้งหมด)",
            zeroRecords: "ไม่พบข้อมูล",
            paginate: {
                first: "หน้าแรก",
                last: "หน้าสุดท้าย",
                next: "ถัดไป",
                previous: "ก่อนหน้า"
            }
        }
    });

    // Filter Vendor & Status
    $.fn.dataTable.ext.search.push(function (settings, data) {
        if (settings.nTable.id !== 'table_OCK_plan') return true;

        var selectedStatusText = $('#ddl_status option:selected').text();
        var selectedVendor = $('#ddl_vendor').val() || [];

        var rowVendor = data[data.length - 1] ? data[data.length - 1].toString().split(' ')[0] : '';
        var rowStatus = data[1] ? data[1].toString().replace(/<[^>]+>/g, '') : '';

        return (selectedVendor.includes('all') || selectedVendor.includes(rowVendor) || selectedVendor.length === 0)
            && (selectedStatusText === 'ทั้งหมด' || rowStatus === selectedStatusText || !selectedStatusText);
    });

    $('#ddl_vendor,#ddl_status').on('change keyup', function () {
        table.draw();
    });

    // ใส่ข้อมูล
    if (DataList.length > 0) {
        let rows = [];

        DataList.forEach((item, i) => {
            var statusBackgroundColor = (item.Status === "OCK") ? "#009b00" : "#ae1100";
            var status_style = `border: solid 1px ${statusBackgroundColor}; background-color: ${statusBackgroundColor}; color: white; border-radius: 20px !important; padding: 5px 10px; width: auto; text-align: center; box-shadow: rgba(60, 64, 67, 0.3) 0px 1px 2px 0px, rgba(60, 64, 67, 0.15) 0px 1px 3px 1px; font-weight: bold;`;

            let coverHtml = item.CoverLOP.map((c, j) => {
                let dayName = new Date(c.cover_date).toLocaleString('en-US', { weekday: 'short' });
                let DayBackgroundColor = {
                    Mon: "#ffef4d", Tue: "#ff91d9", Wed: "#63f16c",
                    Thu: "#f1b063", Fri: "#80d2ff", Sat: "#d18bff", Sun: "#ff6767"
                }[dayName] || "#ffffff";

                let formattedDate = new Date(c.cover_date).toISOString().split('T')[0];
                let SubID = c.SubListID;
                let lopValue = c.LOP || "";

                let styleNon = (SubID === '00000000-0000-0000-0000-000000000000') ? 'style="display:none;"' : '';

                let status_lop_class = (c.Status_LOP === 'F') ? 'data-status-Fixed' : 'data-status-Original';
                let status_lop = (c.Status_LOP === 'F') ? 'F' : 'O';

                let status_cover_date_class = (c.Status_CoverDate === 'F') ? 'data-status-Fixed' : 'data-status-Original';
                let status_cover_date = (c.Status_CoverDate === 'F') ? 'F' : 'O';

                return `<div style="display:flex; flex-direction:column; align-items:center; gap:3px;">
                            <div style="display:flex; align-items:center;">
                                <div id="HisCoverDate_${SubID}" ${styleNon} class="${status_cover_date_class}">${status_cover_date}</div>
                                <input type="date" class="DateCover-Style editable editable-date" data-index="${i}" data-cover="${j}" value="${formattedDate}" style="border:1px solid ${DayBackgroundColor}; background-color:${DayBackgroundColor}; width:120px; margin-bottom:3px;">
                            </div>
                            <div style="display:flex; align-items:center;">
                                <div id="HisLOP_${SubID}" ${styleNon} class="${status_lop_class}">${status_lop}</div>
                                <input type="number" class="DateCover-Style editable editable-lop" data-index="${i}" data-cover="${j}" value="${lopValue}" placeholder="LOP" style="width:120px;">
                            </div>
                        </div>`;
            });

            // เติมให้ครบ columns
            while (coverHtml.length < DataList[0].Cover.length) coverHtml.push('');

            rows.push([
                i + 1,
                `<div style="${status_style}">${item.Status}</div>`,
                item.Part_No,
                item.Description,
                item.Spec_no,
                item.Cycle,
                item.Detail,
                ...coverHtml,
                `${item.Vendor_Code} [ ${item.Vendor_Name} ]`
            ]);
        });

        table.rows.add(rows).draw(false);

    } else {
        Swal.fire({
            icon: 'warning',
            title: 'เกิดข้อผิดพลาด',
            text: 'ไม่พบข้อมูล',
            confirmButtonText: 'ตกลง'
        });
    }
}


//function Binding_Cycle_ListTable() {
//    var tableId = "#table_OCK_plan";

//    // ล้าง DataTable เก่า
//    if ($.fn.DataTable.isDataTable(tableId)) {
//        $(tableId).DataTable().clear().destroy();
//    }

//    $(tableId + " thead").empty();

//    var columns = [
//        { title: "No.", className: "text-center th-no" },
//        { title: "Status", className: "text-center th-status" },
//        { title: "P/N", className: "th-pn" },
//        { title: "Description", className: "th-desc" },
//        { title: "CYCLE", className: "th-cycle" },
//        { title: "Del. Pattern", className: "th-detail" }
//    ];

//    // เพิ่ม Cover columns
//    if (DataList.length > 0) {
//        var engShortMonth = ["Jan", "Feb", "Mar", "Apr", "May", "Jun",
//            "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];

//        DataList[0].Cover.forEach((c) => {
//            let date = new Date(c);
//            let monthIndex = date.getMonth(); // 0-11
//            let monthName = engShortMonth[monthIndex];
//            columns.push({ title: `Cover ${monthName}`, className: "th-cover text-center" });
//        });
//        columns.push({ title: "VDR", className: "th-vdr" });
//    }

//    // สร้าง DataTable ใหม่
//    var table = $(tableId).DataTable({
//        deferRender: true,
//        scroller: true,
//        paging: true,
//        searching: true,
//        ordering: true,
//        columns: columns,
//        createdRow: function (row, data, dataIndex) {
//            $(row).find('td:eq(1)').css({
//                display: 'flex',
//                alignItems: 'center',
//                justifyContent: 'center'
//            });
//        },
//        language: {
//            search: "ค้นหา:",
//            lengthMenu: "แสดง _MENU_ แถว",
//            info: "แสดง _START_ ถึง _END_ จาก _TOTAL_ แถว",
//            infoEmpty: "ไม่มีข้อมูล",
//            infoFiltered: "(กรองจาก _MAX_ แถวทั้งหมด)",
//            zeroRecords: "ไม่พบข้อมูล",
//            paginate: {
//                first: "หน้าแรก",
//                last: "หน้าสุดท้าย",
//                next: "ถัดไป",
//                previous: "ก่อนหน้า"
//            }
//        }
//    });


//    $.fn.dataTable.ext.search.push(function (settings, data, dataIndex) {
//        if (settings.nTable.id !== 'table_OCK_plan') return true;

//        var selectedStatusText = $('#ddl_status option:selected').text(); // ใช้ text แทน value
//        var selectedVendor = $('#ddl_vendor').val(); // array ของ Vendor_Code

//        // Vendor column index สุดท้าย
//        var vendorColumnIndex = data.length - 1;
//        var rowVendor = data[vendorColumnIndex] ? data[vendorColumnIndex].toString() : '';
//        var rowVendorCode = rowVendor.split(' ')[0];

//        // Status column index = 1 (ตาม DataTable ของคุณ)
//        var rowStatus = data[1] ? data[1].toString().replace(/<[^>]+>/g, '') : '';

//        // Filter Vendor
//        var vendorMatch = !selectedVendor || selectedVendor.length === 0 || selectedVendor.includes('all') || selectedVendor.includes(rowVendorCode);

//        // Filter Status โดยใช้ text
//        var statusMatch = !selectedStatusText || selectedStatusText === 'ทั้งหมด' || rowStatus === selectedStatusText;

//        // แถวต้องผ่านทั้ง Vendor และ Status
//        return vendorMatch && statusMatch;
//    });

//    $('#ddl_vendor,#ddl_status').on('change keyup', function () {
//        table.draw();
//    });

//    // ใส่ข้อมูล
//    if (DataList.length > 0) {
//        DataList.forEach(function (item, i) {
//            var statusBackgroundColor = (item.Status === "OCK") ? "#009b00" : "#ae1100";
//            var status_style = `
//                border: solid 1px ${statusBackgroundColor};
//                background-color: ${statusBackgroundColor};
//                color: white;
//                border-radius: 20px !important;
//                padding: 5px 10px;
//                width: auto;
//                text-align: center;
//                box-shadow: rgba(60, 64, 67, 0.3) 0px 1px 2px 0px,
//                            rgba(60, 64, 67, 0.15) 0px 1px 3px 1px;
//                font-weight: bold;
//            `;

//            table.row.add([
//                i + 1,
//                '<div style="' + status_style + '">' + item.Status + '</div>',
//                item.Part_No,
//                item.Description,
//                item.Cycle,
//                item.Detail,
//                ...item.CoverLOP.map((c, j) => {
//                    // หา Day ของวันที่ (Mon, Tue ...)
//                    let dayName = new Date(c.cover_date).toLocaleString('en-US', { weekday: 'short' });

//                    // กำหนดสีตามวัน
//                    let DayBackgroundColor;
//                    switch (dayName) {
//                        case "Mon": DayBackgroundColor = "#ffef4d"; break;
//                        case "Tue": DayBackgroundColor = "#ff91d9"; break;
//                        case "Wed": DayBackgroundColor = "#63f16c"; break;
//                        case "Thu": DayBackgroundColor = "#f1b063"; break;
//                        case "Fri": DayBackgroundColor = "#80d2ff"; break;
//                        case "Sat": DayBackgroundColor = "#d18bff"; break;
//                        case "Sun": DayBackgroundColor = "#ff6767"; break;
//                        default: DayBackgroundColor = "#ffffff";
//                    }

//                    // style ของ span แต่ละ Cover
//                    let Day_style = ` border: solid 1px ${DayBackgroundColor}; background-color: ${DayBackgroundColor}; `;

//                    let formattedDate = new Date(c.cover_date).toISOString().split('T')[0];

//                    let SubID = item.CoverLOP[j].SubListID;

//                    let lopValue = "";
//                    if (item.CoverLOP && item.CoverLOP[j]) {
//                        lopValue = item.CoverLOP[j].LOP || "";
//                    }

//                    let styleNon = '';
//                    if (item.CoverLOP && item.CoverLOP[j].SubListID == '00000000-0000-0000-0000-000000000000') {
//                        styleNon = 'style="display:none;"';
//                    } else {
//                        styleNon = '';
//                    }

//                    let status_lop = "";
//                    let status_lop_class = "";
//                    if (item.CoverLOP && item.CoverLOP[j].Status_LOP == 'O') {
//                        status_lop = item.CoverLOP[j].Status_LOP;
//                        status_lop_class = 'data-status-Original';
//                    } else if (item.CoverLOP && item.CoverLOP[j].Status_LOP == 'F') {
//                        status_lop = item.CoverLOP[j].Status_LOP;
//                        status_lop_class = 'data-status-Fixed';
//                    } else {
//                        status_lop = 'O';
//                        status_lop_class = 'data-status-Original';
//                    }

//                    let status_cover_date = "";
//                    let status_cover_date_class = "";
//                    if (item.CoverLOP && item.CoverLOP[j].Status_CoverDate == 'O') {
//                        status_cover_date = item.CoverLOP[j].Status_CoverDate;
//                        status_cover_date_class = 'data-status-Original';
//                    } else if (item.CoverLOP && item.CoverLOP[j].Status_CoverDate == 'F') {
//                        status_cover_date = item.CoverLOP[j].Status_CoverDate;
//                        status_cover_date_class = 'data-status-Fixed';
//                    } else {
//                        status_cover_date = 'O';
//                        status_cover_date_class = 'data-status-Original';
//                    }

//                    return `<div style="display:flex; flex-direction:column; align-items:center; gap:3px;">
//                                <div style=" display: flex; align-items: center;">
//                                    <div id="HisCoverDate_${SubID}" ${styleNon} class="${status_cover_date_class}">${status_cover_date}</div>
//                                    <input type="date"
//                                        class="DateCover-Style editable editable-date"
//                                        data-index="${i}" data-cover="${j}"
//                                        value="${formattedDate}"
//                                        style="${Day_style}; width:120px; margin-bottom:3px;">
//                                </div>
//                                <div style=" display: flex; align-items: center;">
//                                    <div id="HisLOP_${SubID}" ${styleNon} class="${status_lop_class}">${status_lop}</div>
//                                    <input type="number"
//                                        class="DateCover-Style editable editable-lop"
//                                        data-index="${i}" data-cover="${j}"
//                                        value="${lopValue}"
//                                        placeholder="LOP"
//                                        style="width:120px;">
//                                </div>
//                            </div>`;

//                }),
//                item.Vendor_Code + " [ " + item.Vendor_Name + " ]"
//            ]).draw(false);

//            item.Cover.forEach((c, j) => {
//                let row = table.row(i).node();
//                $(row).find('td').eq(6 + j).css({
//                        'background-color': '#fffee4',
//                        'vertical-align': 'middle'
//                    });
//            });

//            let rowstatus = table.row(i).node();
//            $(rowstatus).find('td').eq(1).css({
//                'vertical-align': 'middle'
//            });

//        });

//    } else {
//        Swal.fire({
//            icon: 'warning',
//            title: 'เกิดข้อผิดพลาด',
//            text: 'ไม่พบข้อมูล',
//            confirmButtonText: 'ตกลง'
//        });
//    }
//}

async function UpdateDataByID(SubID, value, type) {

    let token = localStorage.getItem("authToken"); 

    var data = {
        SubID: SubID,
        value: value,
        type: type
    };

    //showLoader();

    try {
        var model = await $.ajax({
            type: "POST",
            url: urlUpdateDataByID,
            data: JSON.stringify(data),
            dataType: "json",
            contentType: "application/json; charset=utf-8",
            headers: {
                "Authorization": "Bearer " + token
            },
        });

        //hideLoader();

        if (model.success) {
            //await Swal.fire({
            //    icon: 'success',
            //    title: 'สำเร็จ',
            //    text: 'อัพเดทข้อมูลเอกสารสำเร็จ',
            //    confirmButtonText: 'ตกลง'
            //});
        } else {
            throw new Error(model.message || "ไม่สามารถอัพเดทข้อมูลได้");
        }

    } catch (err) {
        //hideLoader();
        await Swal.fire({
            icon: 'error',
            title: 'เกิดข้อผิดพลาด',
            text: err.message || 'เกิดข้อผิดพลาดในการอัพเดทข้อมูล',
            confirmButtonText: 'ตกลง'
        });
    }


}

$('#table_OCK_plan').on('change', '.editable-date', async function () {
    let index = $(this).data('index');
    let field = $(this).data('field');
    let coverIndex = $(this).data('cover');
    let value = $(this).val();
    let statusDiv = $(this).prev();  

    var SubID;

    if (!DataList[index]) return;

    if (coverIndex !== undefined && DataList[index].CoverLOP) {
        DataList[index].CoverLOP[coverIndex].cover_date = value;
        SubID = DataList[index].CoverLOP[coverIndex].SubListID;
    } else if (field) {
        DataList[index][field] = value;
    }

    if (value) {
        let dayName = ["Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat"][new Date(value).getDay()];
        let color = getDayColor(dayName);
        $(this).css({
            "background-color": color,
            "border": `1px solid ${color}`,
            "color": "black"
        });
    } else {
        $(this).css({
            "background-color": "",
            "border": "",
            "color": ""
        });
    }

    if (DataList[index].FileID && DataList[index].FileID !== '00000000-0000-0000-0000-000000000000') {
        await UpdateDataByID(SubID, value, 'date');
    }

    if (statusDiv.hasClass('data-status-Original')) {
        statusDiv.removeClass("data-status-Original")
            .addClass("data-status-Fixed")
            .text('F');
    }

});

$('#table_OCK_plan').on('change', '.editable-lop', async function () {
    let index = $(this).data('index');
    let field = $(this).data('field');
    let coverIndex = $(this).data('cover');
    let value = $(this).val();
    let statusDiv = $(this).prev();
    var SubID;

    if (!DataList[index]) return;

    if (coverIndex !== undefined && DataList[index].CoverLOP && DataList[index].CoverLOP[coverIndex]) {
        SubID = DataList[index].CoverLOP[coverIndex].SubListID;
        DataList[index].CoverLOP[coverIndex].LOP = value;
    } else if (field) {
        DataList[index][field] = value;
    }

    if (DataList[index].FileID && DataList[index].FileID !== '00000000-0000-0000-0000-000000000000') {
        await UpdateDataByID(SubID, value, 'lop'); // ✅ แก้จาก 'date' เป็น 'lop'
    }

    if (statusDiv.hasClass('data-status-Original')) {
        statusDiv.removeClass("data-status-Original")
            .addClass("data-status-Fixed")
            .text('F');
    }
});


$('#btnSaveReport, #btnLoadReport').on('click', async function () {
    const $el = $(this);
    const isActive = $el.attr('active') === 'true' ? 'false' : 'true';
    const otherBtn = $el.attr('id') === 'btnSaveReport' ? '#btnLoadReport' : '#btnSaveReport';

    if (isActive == 'true') {

        $el.attr('active', true).css('filter', 'none');
        $(otherBtn).attr('active', false).css('filter', 'grayscale(1)');

        if ($el.attr('id') == 'btnLoadReport') {
            try {
                await GetListBudgetReport();
            } catch (err) {
                Swal.fire({
                    icon: 'warning',
                    title: 'เกิดข้อผิดพลาด',
                    text: 'เกิดข้อผิดพลาดในการโหลดข้อมูล',
                    confirmButtonText: 'ตกลง'
                });
                return;
            }
        }
    } else {
        $el.attr('active', false).css('filter', 'grayscale(1)');
    }
});



function toggleSlide(button, containerSelector, contentHtml = '') {
    const isActive = $(button).attr('active') === 'true';
    const $container = $(containerSelector);
    const buttonId = $(button).attr('id');

    if (isActive) {

        // ถ้า container ยังไม่มี content ให้สร้าง
        if ($container.children().length === 0 && contentHtml) {
            $container.html(contentHtml);

            // ถ้ามี textarea ภายใน content ให้ bind event ตัวนับ
            const $textarea = $container.find('#note_report');
            const $charCount = $container.find('#charCount');
            const MAX_CHARS = 1000;

            if ($textarea.length && $charCount.length) {
                $textarea.on('input', function () {
                    let val = $(this).val();
                    if (val.length > MAX_CHARS) {
                        val = val.substring(0, MAX_CHARS);
                        $(this).val(val);
                    }
                    $charCount.text(`${val.length} / ${MAX_CHARS}`);
                });
            }
        }

        // ปิด container อื่น ๆ ก่อน (fade + slide)
        $('.style-div.save-div').not($container.children())
            .removeClass('open')
            .on('transitionend', function () { $(this).remove(); });

        // สร้าง content ถ้ายังไม่มี
        if ($container.children().length === 0 && contentHtml) {
            $container.html(contentHtml);
        }

        // เปลี่ยนข้อความตามปุ่ม
        if (buttonId === 'btnSaveReport') {
            $('#textBtnRead').text('อ่าน และ บันทึกไฟล์ Excel');
        } else if (buttonId === 'btnLoadReport') {
            $('#textBtnRead').text('อ่านไฟล์ Excel');
        }

        const $newDiv = $container.children().first();
        // เปิด animation (fade + slide)
        setTimeout(() => $newDiv.addClass('open'), 0);

    } else {
        const $div = $container.children().first();
        $div.removeClass('open'); // fade + slide ปิด
        $div.on('transitionend', function () {
            $(this).remove();
        });

        // ปรับข้อความกลับถ้าต้องการ (optional)
        $('#textBtnRead').text('อ่านไฟล์ Excel');

    }
}


// btnSaveReport
$('#btnSaveReport').on('click', function () {
    const content = `
        <div class="style-div save-div slide-down">
            <div class="slide-inner">
                <div class="row" style="margin-bottom: 20px; display:flex; align-items:center;">
                    <div class="col-sm-6">
                        <label class="control-label">ชื่อไฟล์ (.xlsx) <span style="color:red;">*</span></label>
                        <div><input id="new_name_report" type="text" class="form-control"></div>
                    </div>
                    <div class="col-sm-6">
                        <label class="control-label">การแก้ไข (ครั้งที่) <span style="color:red;">*</span></label>
                        <div><input id="new_revision_report" value="0" type="number" class="form-control"></div>
                    </div>
                </div>
                <div class="row" style="display:flex; align-items:center;">
                    <div class="col-sm-12">
                        <label class="control-label">จดบันทึก </label>
                        <div>
                            <textarea id="note_report" class="form-control" rows="4" placeholder="กรอกรายละเอียดเอกสาร..." style="overflow:hidden; resize:vertical;"></textarea>
                            <div id="charCount" style="position: absolute;bottom: 5px;right: 30px;font-size: 12px;color: gray;">0 / 1000</div>
                        </div>
                    </div>
                </div>
            </div>
        </div>`;
    toggleSlide(this, '#div_save_file', content);
});

// btnLoadReport
$('#btnLoadReport').on('click', function () {
    const content = `
        <div class="style-div save-div slide-down" style="position: relative;">
            <div id="LayoutLoader_DivDataReportList" style="position: absolute;z-index: 1050;top: 0px;left: 0px;width: 100%;height: 100%;background-color: rgba(49, 49, 49, 0.8);display: flex;align-items: center;justify-content: center;">
                <div class="spinner">
                    <div></div>
                    <div></div>
                    <div></div>
                    <div></div>
                    <div></div>
                    <div></div>
                </div>
            </div>
            <div class="slide-inner">
                <table id="table_list_report" class="table table-striped table-bordered table-hover dt-responsive" width="100%" style="position: relative;">
                    <thead>
                        <tr>
                            <th style="width: 10px;" class="control"></th>
                            <th style="width: auto;">Action</th>
                            <th style="width: 20px;">No.</th>
                            <th>File Name</th>
                            <th style="width: 50px;">Revision</th>
                            <th style="width: 50px;">Start Month</th>
                            <th style="width: 50px;">Cover Month</th>
                            <th style="width: auto;">Created By</th>
                            <th style="width: auto;">Created At</th>
                            <th class="none">Notes</th>
                        </tr>
                    </thead>
                    <tbody></tbody>
                </table>
            </div>
        </div>`;
    toggleSlide(this, '#div_load_file', content);
});

var ListBudget = [];

function GetListBudgetReport() {

    ListBudget = [];

    return new Promise((resolve, reject) => {
        $.ajax({
            type: "GET",
            url: urlGetListBudgetReport,
            dataType: "json",
            success: function (model) {
                ListBudget = model.ListBudget;

                Binding_Data_Report_ListTable().then(() => {
                    $('#LayoutLoader_DivDataReportList').fadeOut(400);
                    resolve(model);
                });
            },
            error: function (err) {
                console.log('ajax error', err);
                reject(err);
            }
        });
    });
}



async function Binding_Data_Report_ListTable() {

    return new Promise((resolve, reject) => {
        try {
            var tableId = "#table_list_report";

            // ล้าง DataTable เก่า
            if ($.fn.DataTable.isDataTable(tableId)) {
                $(tableId).DataTable().clear().destroy();
            }


            var table = $(tableId).DataTable({
                paging: true,
                searching: true,
                ordering: true,
                language: {
                    search: "ค้นหา:",
                    lengthMenu: "แสดง _MENU_ แถว",
                    info: "แสดง _START_ ถึง _END_ จาก _TOTAL_ แถว",
                    zeroRecords: "ไม่พบข้อมูล",
                    paginate: {
                        first: "หน้าแรก",
                        last: "หน้าสุดท้าย",
                        next: "ถัดไป",
                        previous: "ก่อนหน้า"
                    }
                },
                responsive: {
                    details: {
                        type: 'column',
                        target: 0
                    }
                },
                columnDefs: [
                    { className: 'control', orderable: false, targets: 0 }
                ]
            });

            // ใส่ข้อมูล
            if (ListBudget.length > 0) {
                ListBudget.forEach((item, i) => {

                    var LoadButton = `<img src="${downloadIconPath}" style=" width: 25px; height: 25px;" />`;
                    var DataButton = `<img src="${getdataIconPath}" style=" width: 25px; height: 25px;" />`;
                    var DeleteButton = `<img src="${deleteIconPath}" style=" width: 25px; height: 25px;" />`;

                    var buttons = `<div style="display: flex; justify-content: center;">
                                        <div name="btnDownloadReport" onclick="DownLoadBudgetReport('${item.FileId}')" style=" margin-right: 10px;" class="btn-Blue-Color">${LoadButton}</div>
                                        <div name="btnUseDataReport" onclick="UseDataBudgetReport('${item.FileId}')" style=" margin-right: 10px;" class="btn-Green-Color">${DataButton}</div>
                                        <div name="btnDeleteReport" onclick="DeleteBudgetReport('${item.FileId}')" class="btn-Red-Color">${DeleteButton}</div>
                                   </div>`;

                    table.row.add([
                        '',
                        buttons,
                        i + 1,
                        `<div style="display: flex; align-items: center;background-color: #d7fad8; border-radius: 10px !important; padding: 5px 15px 5px 15px;width: fit-content;">
                            <img src="${excelIconPath}" style="width: 24px; height: 24px; margin-right: 8px;" />
                            <div style="">${item.File_Name}</div>
                            <div id="ToolTipNote_${item.FileId}" value="${item.Notes || ''}" style="
                                margin-left: 20px;
                                background-color: #91cb8d;
                                padding: 5px 7px;
                                border-radius: 50% !important;
                                font-weight: bold;
                                font-size: 14px;
                                color: white;
                                display: flex;
                                align-items: center;
                                justify-content: center;
                                width: 20px;
                                height: 20px;
                                cursor: pointer;
                            ">!</div>
                        </div>`,
                        item.Revision,
                        item.StartMonth,
                        item.CoverMonth,
                        item.CreatedBy,
                        item.CreatedAt,
                        `<div style="
                            max-width: 1000px;
                            overflow: hidden;
                            word-wrap: break-word;
                            text-overflow: ellipsis;
                        " title="${item.Notes || ''}">
                            ${item.Notes || ''}
                        </div>`
                    ]).draw(false);
                });
            }

            resolve(); // ✅ สำคัญ ต้อง resolve
        } catch (err) {
            reject(err);
        }
    });
}

$(document).on('mouseenter', "[id^='ToolTipNote_']", function () {
    const $input = $(this);
    const val = $input.attr('value');

    var toolstyle = '';

    let text = '';
    text = val;
    toolstyle = 'tooltip-box-note';

    // ลบ tooltip เดิมก่อน
    $input.siblings('.validation-tooltip').remove();

    // สร้าง tooltip ใหม่
    const $tooltip = $(`<div class="${toolstyle} validation-tooltip"></div>`).text(text);
    $input.parent().append($tooltip);

    // คำนวณตำแหน่ง tooltip
    const offset = $input.position();
    const inputHeight = $input.outerHeight();

    $tooltip.css({
        top: offset.top - $tooltip.outerHeight() - 8, // ลอยขึ้นเหนือปุ่ม 8px
        left: offset.left + ($input.outerWidth() / 2) - ($tooltip.outerWidth() / 2) + 20, // จัดให้อยู่กึ่งกลาง
        position: 'absolute'
    }).fadeIn(200);
});

// ซ่อน tooltip เมื่อเอาเมาส์ออก
$(document).on('mouseleave', "[id^='ToolTipNote_']", function () {
    $(this).siblings('.validation-tooltip').fadeOut(200, function () {
        $(this).remove();
    });
});


$(document).on('mouseenter', '[name="btnUseDataReport"], [name="btnDownloadReport"], [name="btnDeleteReport"]', function () {
    const $input = $(this);
    const val = $input.val().trim();

    var toolstyle = '';

    if (val === '') {
        let text = '';
        if ($input.attr('name') === 'btnUseDataReport') {
            text = 'ใช้ข้อมูลเอกสาร';
            toolstyle = 'tooltip-box-usedata';
        } else if ($input.attr('name') === 'btnDownloadReport') {
            text = 'ดาวน์โหลดเอกสาร';
            toolstyle = 'tooltip-box-download';
        } else if ($input.attr('name') === 'btnDeleteReport') {
            text = 'ลบข้อมูลเอกสาร';
            toolstyle = 'tooltip-box-delete';
        }

        // ลบ tooltip เดิมก่อน
        $input.siblings('.validation-tooltip').remove();

        // สร้าง tooltip ใหม่
        const $tooltip = $(`<div class="${toolstyle} validation-tooltip"></div>`).text(text);
        $input.parent().append($tooltip);

        // คำนวณตำแหน่ง tooltip
        const offset = $input.position();
        const inputHeight = $input.outerHeight();

        $tooltip.css({
            top: offset.top - $tooltip.outerHeight() - 8, // ลอยขึ้นเหนือปุ่ม 8px
            left: offset.left + ($input.outerWidth() / 2) - ($tooltip.outerWidth() / 2), // จัดให้อยู่กึ่งกลาง
            position: 'absolute'
        }).fadeIn(200);

    }
});

// ซ่อน tooltip เมื่อเอาเมาส์ออก
$(document).on('mouseleave', '[name="btnUseDataReport"], [name="btnDownloadReport"], [name="btnDeleteReport"]', function () {
    $(this).siblings('.validation-tooltip').fadeOut(200, function () {
        $(this).remove();
    });
});

function DownLoadBudgetReport(fileID) {
    window.location.href = `${urlDownloadBudgetReport}?fileId=${fileID}`;
}

async function DeleteBudgetReport(fileID) {
    const result = await Swal.fire({
        title: "ยืนยัน?",
        text: "ยืนยันที่จะลบข้อมูลเอกสารนี้หรือไม่!",
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: "ตกลง",
        cancelButtonText: "ยกเลิก",
        reverseButtons: false
    });

    if (!result.isConfirmed) {
        return null; // กรณีผู้ใช้กด cancel
    }

    $('#LayoutLoader_DivDataReportList').fadeIn(400);

    try {
        // เรียก AJAX ลบข้อมูล
        const model = await $.ajax({
            type: "POST",
            url: urlDeleteBudgetReport,
            data: { fileID: fileID },
            dataType: "json"
        });

        // รีโหลดข้อมูลตาราง
        await GetListBudgetReport();

        $('#LayoutLoader_DivDataReportList').fadeOut(400);

        await Swal.fire({
            icon: 'success',
            title: 'สำเร็จ',
            text: 'ลบข้อมูลเอกสารสำเร็จแล้ว',
            confirmButtonText: 'ตกลง'
        });

        return model;
    } catch (err) {
        $('#LayoutLoader_DivDataReportList').fadeOut(400);
        await Swal.fire({
            icon: 'error',
            title: 'เกิดข้อผิดพลาด',
            text: 'เกิดข้อผิดพลาดในการลบหรือโหลดข้อมูล',
            confirmButtonText: 'ตกลง'
        });
        throw err;
    }
}

var Header_DataList;

//function UseDataBudgetReport(fileID) {
//    return new Promise((resolve, reject) => {
//        $.ajax({
//            type: "GET",
//            url: urlLoadData_Budget_Request,
//            dataType: "json",
//            data: { fileId: fileID },
//            success: function (model) {
//                DataList = model.dataList.Details;
//                Header_DataList = model.dataList.Header;
//                resolve(model);
//            },
//            error: function (err) {
//                console.log('ajax error', err);
//                reject(err);
//            }
//        });
//    });
//}

async function UseDataBudgetReport(fileID) {
    const result = await Swal.fire({
        title: "ยืนยัน?",
        text: "ยืนยันที่จะใช้ข้อมูลเอกสารนี้หรือไม่!",
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: "ตกลง",
        cancelButtonText: "ยกเลิก",
        reverseButtons: false
    });

    if (!result.isConfirmed) {
        return null; // กรณีผู้ใช้กด cancel
    }

    showLoader();

    try {
        // เรียก AJAX ลบข้อมูล
        const model = await $.ajax({
            type: "GET",
            url: urlLoadData_Budget_Request,
            data: { fileID: fileID },
            dataType: "json"
        });

        if (!model.success) {
            throw new Error(model.message || "ไม่สามารถโหลดข้อมูลได้");
        }

        if (myDropzone && myDropzone.files.length > 0) {
            myDropzone.removeAllFiles(true);
        }

        var Base64_DataList = model.dataList.Details_base64String;

        var compressedData = base64ToUint8Array(Base64_DataList);

        var jsonString = pako.ungzip(compressedData, { to: 'string' });

        DataList = JSON.parse(jsonString);

        Header_DataList = model.dataList.Header;

        await LoadFileToDropzone(fileID, myDropzone);
        await SetDataHeader(Header_DataList);

        if (DataList.length > 0) {
            GetListDDLVendor(DataList);
            GetListDDLCoverMonth();
        }

        Binding_Cycle_ListTable(DataList);
        $('#plan_main_div').css('display', 'flex');
        $('#plan_detail_div').css('display', 'flex');

        hideLoader();

        await Swal.fire({
            icon: 'success',
            title: 'สำเร็จ',
            text: 'โหลดข้อมูลเอกสารสำเร็จ',
            confirmButtonText: 'ตกลง'
        });

        return { DataList, Header_DataList }; 
    } catch (err) {
        hideLoader();
        await Swal.fire({
            icon: 'error',
            title: 'เกิดข้อผิดพลาด',
            text: 'เกิดข้อผิดพลาดในการโหลดข้อมูล',
            confirmButtonText: 'ตกลง'
        });
        throw err;
    }
}

async function LoadFileToDropzone(fileID, dropzoneInstance) {
    try {

        const response = await fetch(`${urlDownloadBudgetReport}?fileId=${fileID}`);
        if (!response.ok) throw new Error("โหลดไฟล์ล้มเหลว");

        const contentDisposition = response.headers.get("Content-Disposition");
        let fileName = "downloaded_file.xlsx";
        if (contentDisposition && contentDisposition.includes("filename=")) {
            fileName = contentDisposition.split("filename=")[1].replace(/["']/g, "");
        }

        const fileBlob = await response.blob();

        // สร้าง File object จริง
        const file = new File([fileBlob], fileName, { type: fileBlob.type });

        // เพิ่มไฟล์เข้า Dropzone (จริง ๆ)
        dropzoneInstance.addFile(file); // <-- สำคัญ ใช้ addFile แทน emit
        // addFile จะเพิ่มไฟล์เข้า dropzoneInstance.files และ UI อัตโนมัติ

        // เพิ่ม thumbnail สำหรับ Excel
        if (file.name.endsWith(".xls") || file.name.endsWith(".xlsx") || file.name.endsWith(".xlsm")) {
            dropzoneInstance.emit("thumbnail", file, "/WEB_PU_APPLICATION/assets/pages/img/excel-50-color.png");
        }

        $('#h_dropzone').hide();
        $('#p_dropzone').hide();

        console.log("โหลดไฟล์จากเซิร์ฟเวอร์เข้า Dropzone สำเร็จ และอยู่ใน myDropzone.files");
    } catch (err) {
        console.error(err);
    }
}



function SetDataHeader(Header_DataList) {

    if (Header_DataList) {

        $('#start_month').val(Header_DataList.StartMonth);
        $('#cover_month').val(Header_DataList.CoverMonth);

    }

}

var ListVendorSelected = [];
var ListVendorAll = [];

function GetListDDLVendor(DataLists) {
    if (!Array.isArray(DataLists)) return;

    // สร้าง list ที่ไม่ซ้ำกัน
    const uniqueVendors = DataLists.reduce((acc, current) => {
        if (!acc.some(item => item.Vendor_Code === current.Vendor_Code)) {
            acc.push({
                Vendor_Code: current.Vendor_Code,
                Vendor_Name: current.Vendor_Name
            });
        }
        return acc;
    }, []);

    // ล้าง dropdown เดิมก่อน
    $('#ddl_vendor').empty();

    // เพิ่ม option แรก (default)
    //$('#ddl_vendor').append($('<option></option>').val('all').text('ทั้งหมด'));

    // เพิ่มรายการ vendor ทั้งหมด
    $.each(uniqueVendors, function (index, e) {
        $('#ddl_vendor').append(
            $('<option></option>').val(e.Vendor_Code).text(e.Vendor_Code + ' [ ' + e.Vendor_Name + ' ]')
        );
    });

    $('#ddl_vendor').select2({
        placeholder: "กรุณาเลือก Vendor",
        allowClear: true,
        width: '100%'  // ต้องกำหนด
    });

    //Binding Table Vendor
    ListVendorSelected = [];
    ListVendorAll = [];
    ListVendorAll = uniqueVendors
    BindingVendorTableInModal(uniqueVendors);

}

function BindingVendorTableInModal(uniqueVendors) {

    $('#Detail_Vendor_list_table').DataTable().destroy();
    var table = $('#Detail_Vendor_list_table').DataTable({
        paging: true,
        searching: true,
        ordering: true,
        columnDefs: [
            {
                orderable: false,       // ปิด sort
                targets: 0,             // column แรก
                className: ''           // เอา class sorting ทุกชนิดออก
            }
        ],
        language: {
            search: "ค้นหา:",
            lengthMenu: "แสดง _MENU_ แถว",
            info: "แสดง _START_ ถึง _END_ จาก _TOTAL_ แถว",
            infoEmpty: "ไม่มีข้อมูล",
            infoFiltered: "(กรองจาก _MAX_ แถวทั้งหมด)",
            zeroRecords: "ไม่พบข้อมูล",
            paginate: {
                first: "หน้าแรก",
                last: "หน้าสุดท้าย",
                next: "ถัดไป",
                previous: "ก่อนหน้า"
            }
        }
    });

    table.clear().draw();

    uniqueVendors.forEach(function (item, index) {

        table.row.add([
            `<div class="checkbox-wrapper-19" style="margin-left: 10px;">
                <input id="cb_vendor_${item.Vendor_Code}" type="checkbox">
                    <label class="check-box" for="cb_vendor_${item.Vendor_Code}" style="margin-bottom: 0px;">
                    </label>
             </div>`,
            item.Vendor_Code,
            item.Vendor_Name
        ]).draw();

    });
}


$(document).on('click', '[id^=cb_vendor_]', function () {
    let isChecked = $(this).is(':checked');
    let id = $(this).attr('id');
    let vd = id.split('_')[2];

    //console.log('Clicked vendor id:', vd);

    var table = $('#Detail_Vendor_list_table').DataTable();

    if (id === 'cb_vendor_all') {
        if (isChecked) {
            // ติ๊ก checkbox ทุก row ทุกหน้า
            table.rows().nodes().to$().find('[id^=cb_vendor_]').prop('checked', true);
            ListVendorSelected = [...ListVendorAll];
        } else {
            table.rows().nodes().to$().find('[id^=cb_vendor_]').prop('checked', false);
            ListVendorSelected = [];
        }
    } else {
        if (isChecked) {
            let selectedVendor = ListVendorAll.find(v => v.Vendor_Code == vd);
            if (selectedVendor && !ListVendorSelected.includes(selectedVendor)) {
                ListVendorSelected.push(selectedVendor);
            }
        } else {
            ListVendorSelected = ListVendorSelected.filter(v => v.Vendor_Code != vd);
        }

        // ปรับ checkbox "all" อัตโนมัติ
        $('#cb_vendor_all').prop('checked', ListVendorSelected.length === ListVendorAll.length);
    }

    //console.log('Selected Vendors:', ListVendorSelected);
});





function GetListDDLCoverMonth() {
    var startMonthStr = $('#start_month').val();
    var coverMonth = parseInt($('#cover_month').val()) || 0; 

    if (!startMonthStr || coverMonth <= 0) return;

    var listMonthCover = [];

    // แยกปีและเดือนจาก startMonthStr
    var parts = startMonthStr.split('-');
    var year = parseInt(parts[0]);
    var month = parseInt(parts[1]) + 1; // 1-12

    for (var i = 0; i < coverMonth; i++) {
        var currentMonth = month + i;
        var currentYear = year;

        if (currentMonth > 12) {
            currentMonth = currentMonth - 12;
            currentYear = year + 1;
        }

        // สร้าง text ของเดือน เช่น 'Aug 2025'
        var date = new Date(currentYear, currentMonth - 1 , 1);
        var monthText = date.toLocaleString('en-US', { month: 'short' }) + ' ' + currentYear;

        listMonthCover.push({
            month: `${currentYear}-${currentMonth.toString().padStart(2, '0')}`,
            month_text: monthText
        });
    }

    // เติม dropdown
    var ddl = $('#ddl_month_cover');
    ddl.empty();
    ddl.append($('<option></option>').val('all').text('ทั้งหมด'));

    listMonthCover.forEach(function (e) {
        ddl.append($('<option></option>').val(e.month).text(e.month_text));
    });
}

$('#ddl_month_cover').on('change keyup', function () {

    if ($(this).val() != 'all') {
        var month = $(this).val().split('-')[1];
        var years = $(this).val().split('-')[0];
        var DateDefault = years + '-' + month + '-01';

        $('#new_cover_date').val(DateDefault);
    } else {
        $('#new_cover_date').val('');
    }

});


async function UpdateDataBudgetReoport() {

    let token = localStorage.getItem("authToken"); 
    var FileID = '';

    const vendor = $('#ddl_vendor').val() || '';
    const status = $('#ddl_status').val() || '';
    const status_text = $('#ddl_status option:selected').text() || '';
    const new_cover_date = $('#new_cover_date').val() || '';
    const new_lop = $('#new_lop').val() || '';
    const cover_month_change = $('#ddl_month_cover').val();

    var Status_New_LOP;
    var cb_New_LOP = $('#cb_new_lop').prop('checked');

    if (cb_New_LOP == true) {
        Status_New_LOP = 'Y';
    } else {
        Status_New_LOP = 'N';
    }

    var Status_New_Cover_Date;
    var cb_New_Cover_Date = $('#cb_new_cover_date').prop('checked');

    if (cb_New_Cover_Date == true) {
        Status_New_Cover_Date = 'Y';
    } else {
        Status_New_Cover_Date = 'N';
    }

    if (DataList.length > 0 && DataList[0].FileID != '00000000-0000-0000-0000-000000000000') {

        FileID = DataList[0].FileID;
        
        const data = {
            FileID: FileID,
            Vendor: vendor,
            Status: status,
            New_Cover_Date: new_cover_date,
            New_LOP: new_lop,
            Status_New_LOP: Status_New_LOP,
            Status_New_Cover_Date: Status_New_Cover_Date,
            cover_month_change: cover_month_change,
            status_text: status_text
        };

        const result = await Swal.fire({
            title: "ยืนยัน?",
            text: "ยืนยันการเปลี่ยนแปลงข้อมูลเอกสารหรือไม่!",
            icon: "warning",
            showCancelButton: true,
            confirmButtonText: "ตกลง",
            cancelButtonText: "ยกเลิก",
            reverseButtons: false
        });

        if (!result.isConfirmed) return;

        showLoader();

        try {
            const model = await $.ajax({
                type: "POST",
                url: urlUpdateDataBudgetReoport,
                data: JSON.stringify(data),
                dataType: "json",
                contentType: "application/json; charset=utf-8",
                headers: {
                    "Authorization": "Bearer " + token
                },
            });

            await GetDataListRefresh(FileID);

            hideLoader();

            if (model.success) {
                await Swal.fire({
                    icon: 'success',
                    title: 'สำเร็จ',
                    text: 'อัพเดทข้อมูลเอกสารสำเร็จ',
                    confirmButtonText: 'ตกลง'
                });        

            } else {
                throw new Error(model.message || "ไม่สามารถอัพเดทข้อมูลได้");
            }

        } catch (err) {
            hideLoader();
            console.error('UpdateDataBudgetReoport error:', err);
            await Swal.fire({
                icon: 'error',
                title: 'เกิดข้อผิดพลาด',
                text: err.message || 'เกิดข้อผิดพลาดในการอัพเดทข้อมูล',
                confirmButtonText: 'ตกลง'
            });
        }
    } else {

        showLoader();

        try {
            // ให้ browser render loader ก่อนเริ่ม process หนัก
            showLoader();

            try {
                // ให้ browser render loader ก่อนเริ่ม process หนัก
                await new Promise(resolve => setTimeout(resolve, 200));
                // หรือใช้: await new Promise(requestAnimationFrame);

                if (vendor.length > 0) {
                    for (var i = 0; i < vendor.length; i++) {
                        if (DataList.length > 0) {
                            DataList.forEach(item => {

                                const noMatchVendor = (vendor[i] !== 'all' && item.Vendor_Code !== vendor[i]);
                                const noMatchStatus = (status !== 'all' && item.Status !== status_text);
                                const noMatchCoverMonth =
                                    (cover_month_change !== 'all' &&
                                        !item.CoverLOP.some(c => typeof c.cover_date === 'string' && c.cover_date.startsWith(cover_month_change)));

                                if (noMatchVendor || noMatchStatus || noMatchCoverMonth) return;

                                item.CoverLOP.forEach(c => {
                                    let coverIdx = -1;
                                    if (cover_month_change !== 'all') {
                                        const [year, month] = cover_month_change.split('-');
                                        coverIdx = item.Cover.findIndex(date => date.startsWith(`${year}-${month}`));
                                    }

                                    if (cover_month_change === 'all') {
                                        if (Status_New_LOP === 'Y') {
                                            c.LOP = new_lop;
                                        }
                                    } else {
                                        if (coverIdx !== -1) {
                                            if (Status_New_LOP === 'Y') {
                                                item.CoverLOP[coverIdx].LOP = new_lop;
                                            }
                                        }
                                    }

                                    if (Status_New_Cover_Date === 'Y') {
                                        if (cover_month_change === 'all') {
                                            c.cover_date = new_cover_date;
                                        } else {
                                            if (coverIdx !== -1) {
                                                item.CoverLOP[coverIdx].cover_date = new_cover_date;
                                            }
                                        }
                                    }
                                });
                            });

                            Binding_Cycle_ListTable(DataList);
                        }
                    }
                }

                

                hideLoader();

            } catch (err) {
                hideLoader();
            }

            // หรือใช้: await new Promise(requestAnimationFrame);

            if (DataList.length > 0) {
                DataList.forEach(item => {
                    const noMatchVendor = (vendor !== 'all' && item.Vendor_Code !== vendor);
                    const noMatchStatus = (status !== 'all' && item.Status !== status_text);
                    const noMatchCoverMonth =
                        (cover_month_change !== 'all' &&
                            !item.CoverLOP.some(c => typeof c.cover_date === 'string' && c.cover_date.startsWith(cover_month_change)));

                    if (noMatchVendor || noMatchStatus || noMatchCoverMonth) return;

                    item.CoverLOP.forEach(c => {
                        let coverIdx = -1;
                        if (cover_month_change !== 'all') {
                            const [year, month] = cover_month_change.split('-');
                            coverIdx = item.Cover.findIndex(date => date.startsWith(`${year}-${month}`));
                        }

                        if (cover_month_change === 'all') {
                            if (Status_New_LOP === 'Y') {
                                c.LOP = new_lop;
                            }
                        } else {
                            if (coverIdx !== -1) {
                                if (Status_New_LOP === 'Y') {
                                    item.CoverLOP[coverIdx].LOP = new_lop;
                                }
                            }
                        }

                        if (Status_New_Cover_Date === 'Y') {
                            if (cover_month_change === 'all') {
                                c.cover_date = new_cover_date;
                            } else {
                                if (coverIdx !== -1) {
                                    item.CoverLOP[coverIdx].cover_date = new_cover_date;
                                }
                            }
                        }
                    });
                });

                Binding_Cycle_ListTable(DataList);
            }

            hideLoader();

        } catch (err) {
            hideLoader();
        }


        

        

    }
    
}

$('#cb_new_lop, #cb_new_cover_date').on('click', function () {
    var cbId = $(this).attr('id');
    var targetId = cbId.replace('cb_', '');
    var $target = $(`#${targetId}`);

    // เปิด/ปิด input ตาม checkbox
    $target.prop('disabled', !$(this).prop('checked'));

    if (!$(this).prop('checked')) {
        // ตรวจสอบ type ของ input
        var type = $target.attr('type');
        if (type === 'date') {
            $target.val(''); // ล้างวันที่
        } else if (type === 'number') {
            $target.val(0); // ตั้งเป็น 0
        } else {
            $target.val(''); // default
        }
    }
});


async function GetDataListRefresh(FileID) {

    try {
        // เรียก AJAX ลบข้อมูล
        const model = await $.ajax({
            type: "GET",
            url: urlLoadData_Budget_Request,
            data: { fileID: FileID },
            dataType: "json"
        });

        if (!model.success) {
            throw new Error(model.message || "ไม่สามารถโหลดข้อมูลได้");
        }

        var Base64_DataList = model.dataList.Details_base64String;

        var compressedData = base64ToUint8Array(Base64_DataList);

        var jsonString = pako.ungzip(compressedData, { to: 'string' });

        DataList = JSON.parse(jsonString);

        Header_DataList = model.dataList.Header;

        await SetDataHeader(Header_DataList);

        if (DataList.length > 0) {
            GetListDDLVendor(DataList);
            GetListDDLCoverMonth();
        }

        Binding_Cycle_ListTable(DataList);

        return { DataList, Header_DataList };
    } catch (err) {
        await Swal.fire({
            icon: 'error',
            title: 'เกิดข้อผิดพลาด',
            text: 'เกิดข้อผิดพลาดในการโหลดข้อมูล',
            confirmButtonText: 'ตกลง'
        });
        throw err;
    }

}

function ClearFilter() {

    $(`#ddl_status,#ddl_month_cover`).val('all').trigger('change');
    $(`#new_cover_date`).val('');
    $(`#new_lop`).val(0);
    $(`#cb_new_cover_date,#cb_new_lop`).prop('checked',false).trigger('change');
    $(`#new_cover_date,#new_lop`).prop('disabled', true);
}

$(document).on('input', '#new_name_report', async function () {
    const FileName = $(this).val();

    if (!FileName) {
        $('#new_revision_report').val(0);
        return;
    }

    try {
        const revision = await CheckCurrentRevisionByFileName(FileName);

        if (revision !== null && revision !== undefined && revision !== '') {
            $('#new_revision_report').val(revision);
        } else {
            $('#new_revision_report').val(0);
        }
    } catch (err) {
        console.error('Check revision error:', err);
        $('#new_revision_report').val(0);
    }
});


async function CheckCurrentRevisionByFileName(FileName) {
    var revision = '0';

    try {
        const model = await $.ajax({
            type: "GET",
            url: urlCheckCurrentRevisionByFileName,
            data: { FileName: FileName },
            dataType: "json"
        });

        if (!model.success) {
            throw new Error(model.message || "ไม่สามารถโหลดข้อมูลได้");
        } else {
            revision = model.revision || '0';
        }

        return revision;

    } catch (err) {
        await Swal.fire({
            icon: 'error',
            title: 'เกิดข้อผิดพลาด',
            text: err.message || 'เกิดข้อผิดพลาดในการโหลดข้อมูล',
            confirmButtonText: 'ตกลง'
        });
        throw err;
    }
}



//const exchangeInput = document.getElementById("Exchange_Rate");

//exchangeInput.addEventListener("keypress", function (e) {
//    const char = String.fromCharCode(e.which);

//    if (!/[0-9.]/.test(char)) {
//        e.preventDefault();
//    }
    
//    if (char === "." && this.value.includes(".")) {
//        e.preventDefault();
//    }
//});

//exchangeInput.addEventListener("input", function () {
//    this.value = this.value.replace(/[^0-9.]/g, '');
//});

//exchangeInput.addEventListener("blur", function () {
//    let value = parseFloat(this.value.replace(/,/g, ''));
//    if (!isNaN(value)) {
//        this.value = value.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 5 });
//    } else {
//        this.value = "0.00";
//    }
//});

//exchangeInput.addEventListener("focus", function () {
//    this.value = this.value.replace(/,/g, '');
//});


function getDayColor(day) {
    switch (day) {
        case "Mon": return "#ffef4d"; // จันทร์
        case "Tue": return "#ff91d9"; // อังคาร
        case "Wed": return "#63f16c"; // พุธ
        case "Thu": return "#f1b063"; // พฤหัส
        case "Fri": return "#80d2ff"; // ศุกร์
        case "Sat": return "#d18bff"; // เสาร์
        case "Sun": return "#ff6767"; // อาทิตย์
        default: return "#ffffff";
    }
}


$(document).on('click', "[id^='HisCoverDate_']", async function () {

    let SubID = $(this).attr('id');
    SubID = SubID.split('_')[1];
    GetHistoryCoverDate(SubID);

});

$(document).on('click', "[id^='HisLOP_']", async function () {

    let SubID = $(this).attr('id');
    SubID = SubID.split('_')[1];
    GetHistoryLOP(SubID);

});

async function GetHistoryCoverDate(SubID) {
    $('#MD_HistoryCoverDate').modal('show');

    try {
        const model = await $.ajax({
            type: "GET",
            url: urlGetHistoryCoverDate,
            data: { SubID: SubID },
            dataType: "json"
        });

        if (!model.success) {
            throw new Error(model.message || "ไม่สามารถโหลดข้อมูลได้");
        } else {
            let ListCoverDate = model.HistoryCoverDate;
            await BindingHistoryCoverDate(ListCoverDate);
        }

    } catch (err) {
        await Swal.fire({
            icon: 'error',
            title: 'เกิดข้อผิดพลาด',
            text: err.message || 'เกิดข้อผิดพลาดในการโหลดข้อมูล',
            confirmButtonText: 'ตกลง',
            backdrop: false,
            customClass: {
                popup: 'swal-inside-modal'
            }
        });
        throw err;
    }
}

function BindingHistoryCoverDate(ListCoverDate) {

    $('#HistoryCoverDate_table').DataTable().destroy();
    var table = $('#HistoryCoverDate_table').DataTable({
        paging: true,
        searching: true,
        ordering: true,
        language: {
            search: "ค้นหา:",
            lengthMenu: "แสดง _MENU_ แถว",
            info: "แสดง _START_ ถึง _END_ จาก _TOTAL_ แถว",
            infoEmpty: "ไม่มีข้อมูล",
            infoFiltered: "(กรองจาก _MAX_ แถวทั้งหมด)",
            zeroRecords: "ไม่พบข้อมูล",
            paginate: {
                first: "หน้าแรก",
                last: "หน้าสุดท้าย",
                next: "ถัดไป",
                previous: "ก่อนหน้า"
            }
        }
    });

    table.clear().draw();

    ListCoverDate.forEach(function (item, index) {

        table.row.add([
            index + 1,
            item.NewCoverDate,
            item.FixedBy,
            item.FixedDate
        ]).draw();

    });

}

async function GetHistoryLOP(SubID) {

    $('#MD_HistoryLOP').modal('show');

    try {
        const model = await $.ajax({
            type: "GET",
            url: urlGetHistoryLOP,
            data: { SubID: SubID },
            dataType: "json"
        });

        if (!model.success) {
            throw new Error(model.message || "ไม่สามารถโหลดข้อมูลได้");
        } else {
            let ListLOP = model.HistoryLOP;
            await BindingHistoryLOP(ListLOP);
        }

    } catch (err) {
        await Swal.fire({
            icon: 'error',
            title: 'เกิดข้อผิดพลาด',
            text: err.message || 'เกิดข้อผิดพลาดในการโหลดข้อมูล',
            confirmButtonText: 'ตกลง',
            backdrop: false,
            customClass: {
                popup: 'swal-inside-modal'
            }
        });
        throw err;
    }

}

function BindingHistoryLOP(ListLOP) {

    $('#HistoryLOP_table').DataTable().destroy();
    var table = $('#HistoryLOP_table').DataTable({
        paging: true,
        searching: true,
        ordering: true,
        language: {
            search: "ค้นหา:",
            lengthMenu: "แสดง _MENU_ แถว",
            info: "แสดง _START_ ถึง _END_ จาก _TOTAL_ แถว",
            infoEmpty: "ไม่มีข้อมูล",
            infoFiltered: "(กรองจาก _MAX_ แถวทั้งหมด)",
            zeroRecords: "ไม่พบข้อมูล",
            paginate: {
                first: "หน้าแรก",
                last: "หน้าสุดท้าย",
                next: "ถัดไป",
                previous: "ก่อนหน้า"
            }
        }
    });

    table.clear().draw();

    ListLOP.forEach(function (item, index) {

        table.row.add([
            index + 1,
            item.NewLOP,
            item.FixedBy,
            item.FixedDate
        ]).draw();

    });

}

$(document).on('mouseenter', "[id^='HisCoverDate_'], [id^='HisLOP_']", function () {
    const $input = $(this);
    const val = $input.val().trim();

    var toolstyle = '';

    if (val === '') {
        let text = '';
        if ($input.text() === 'O') {
            text = 'ข้อมูลดั่งเดิม';
            toolstyle = 'tooltip-box-usedata';
        } else if ($input.text() === 'F') {
            text = 'ข้อมูลถูกแก้ไข';
            toolstyle = 'tooltip-box-delete';
        }

        // ลบ tooltip เดิมก่อน
        $input.siblings('.validation-tooltip').remove();

        // สร้าง tooltip ใหม่
        const $tooltip = $(`<div class="${toolstyle} validation-tooltip"></div>`).text(text);
        $input.parent().append($tooltip);

        // คำนวณตำแหน่ง tooltip
        const offset = $input.position();
        const inputHeight = $input.outerHeight();

        $tooltip.css({
            top: offset.top - $tooltip.outerHeight() - 8, // ลอยขึ้นเหนือปุ่ม 8px
            left: offset.left + ($input.outerWidth() / 2) - ($tooltip.outerWidth() / 2), // จัดให้อยู่กึ่งกลาง
            position: 'absolute'
        }).fadeIn(200);

    }
});

// ซ่อน tooltip เมื่อเอาเมาส์ออก
$(document).on('mouseleave', "[id^='HisCoverDate_'], [id^='HisLOP_']", function () {
    $(this).siblings('.validation-tooltip').fadeOut(200, function () {
        $(this).remove();
    });
});










