$(document).ready(function () {

    load_Language_login();
    Load_User_Status();
    changeLanguage_text_T2();

    //if (localStorage.Employee_No_Login == '2404002' || localStorage.Employee_No_Login == '0210003' || localStorage.Employee_No_Login == '0001003' || localStorage.Employee_No_Login == '2207001') {
    //    $('#div_H_Report').show();
    //    $('#div_Report').show();
    //} else {
    //    $('#div_H_Report').hide();
    //    $('#div_Report').hide();
    //}

});

window.todo_Quiz = function () {
    $('#div_quiz').show();
    var element = document.getElementById("div_quiz");
    element.scrollIntoView({ behavior: "smooth", block: "center" });
    element.focus();
};



window.Submit_Answer = function () {

    var text_header;
    var text_main;

    var Con_text;
    var Can_text;

    var R_Q1;
    var R_Q2;
    var R_Q3;
    var R_Q4;
    var R_Q5;
    var Score_all = 0;

    if (localStorage.selectedLanguage == 'EN') {
        text_header = 'Confirm answer';
        text_main = 'Do you want to confirm your answer ?';
        Con_text = 'OK';
        Can_text = 'Cancel';
    } else if (localStorage.selectedLanguage == 'TH') {
        text_header = 'ยืนยันคำตอบ';
        text_main = 'ท่านต้องการยืนยันคำตอบหรือไม่ ?';
        Con_text = 'ตกลง';
        Can_text = 'ยกเลิก';
    } else if (localStorage.selectedLanguage == 'JP') {
        text_header = '回答を確認';
        text_main = '回答を確認しますか ?';
        Con_text = 'わかった';
        Can_text = 'キャンセル';
    }


};

function onPrevPage2() {
    if (pageNum <= 1) {
        return;
    }
    pageNum = 1;
    queueRenderPage(pageNum);
}

function Load_User_Status() {

    console.log(apiUrl + Load_User_StatusURL_2025);

}



//------- PDF --------


let pdfDoc = null,
    pageNum = 1,
    pageRendering = false,
    pageNumPending = null,
    scale = 1.5;

const canvas = document.getElementById('the-canvas');
const ctx = canvas.getContext('2d');

// ---------------- linkService สำหรับ internal & external link ----------------
const linkService = {
    pdfDocument: null,
    setDocument: function (pdfDoc) { this.pdfDocument = pdfDoc; },
    externalLinkTarget: 2,
    addLinkAttributes: function (link, url, newWindow) {
        link.href = url;
        link.target = "_blank";
    },
    navigateTo: function (dest) {
        if (!dest) return;
        // internal link อาจเป็น array
        if (Array.isArray(dest) && pdfDoc) {
            pdfDoc.getPageIndex(dest[0]).then(function (pageIndex) {
                queueRenderPage(pageIndex + 1);
            });
        } else if (typeof dest === "object" && dest.num) {
            queueRenderPage(dest.num);
        } else {
            queueRenderPage(1);
        }
    },
    goToDestination: function (dest) { this.navigateTo(dest); },
    getDestinationHash: function (dest) { return ""; },
    getAnchorUrl: function (anchor) { return ""; },
    openExternalLink: function (url) { window.open(url, "_blank"); }
};

// ---------------- Render Page ----------------
function renderPage(num) {
    pageRendering = true;

    pdfDoc.getPage(num).then(function (page) {
        const viewport = page.getViewport({ scale: scale });
        canvas.width = viewport.width;
        canvas.height = viewport.height;

        const renderContext = { canvasContext: ctx, viewport: viewport };
        page.render(renderContext).promise.then(function () {
            // Render annotation layer
            page.getAnnotations().then(function (annotationsData) {
                const annotationLayerDiv = document.getElementById('annotationLayer');
                annotationLayerDiv.innerHTML = "";

                // สำคัญที่สุด!
                annotationLayerDiv.style.setProperty('--scale-factor', scale);

                // sync ขนาดกับ canvas
                annotationLayerDiv.style.width = canvas.width + "px";
                annotationLayerDiv.style.height = canvas.height + "px";

                pdfjsLib.AnnotationLayer.render({
                    viewport: viewport.clone({ dontFlip: true }),
                    div: annotationLayerDiv,
                    annotations: annotationsData,
                    page: page,
                    linkService: linkService,
                    renderInteractiveForms: true
                });

            });


            pageRendering = false;
            if (pageNumPending !== null) {
                renderPage(pageNumPending);
                pageNumPending = null;
            }
        });
    });

    document.getElementById('page_num').textContent = num;

    // ปุ่ม Save
    const ipage_count = pdfDoc.numPages;
    const btn_Save = document.getElementById('btn_Save');
    if (num === ipage_count) {
        if (typeof sEmp_Test_Status_2025 !== 'undefined' && sEmp_Test_Status_2025 === "Y") {
            btn_Save.style.display = 'none';
        } else {
            btn_Save.style.display = 'block';
        }
    } else {
        btn_Save.style.display = 'none';
    }
}

// ---------------- Queue render ----------------
function queueRenderPage(num) {
    if (pageRendering) {
        pageNumPending = num;
    } else {
        renderPage(num);
    }
}

// ---------------- Navigation ----------------
function onPrevPage() {
    if (pageNum <= 1) return;
    pageNum--;
    queueRenderPage(pageNum);
}
function onNextPage() {
    if (pageNum >= pdfDoc.numPages) return;
    pageNum++;
    queueRenderPage(pageNum);
}
document.getElementById('prev') ?.addEventListener('click', onPrevPage);
document.getElementById('next') ?.addEventListener('click', onNextPage);

// ---------------- Load PDF ----------------
pdfjsLib.getDocument(url).promise.then(function (pdfDoc_) {
    pdfDoc = pdfDoc_;
    linkService.setDocument(pdfDoc);
    document.getElementById('page_count').textContent = pdfDoc.numPages;
    renderPage(pageNum);
});


















function load_Language_login() {

    $('#HmyLoader').hide();
    var Current_Language = localStorage.selectedLanguage;

    if (Current_Language == 'EN' || Current_Language == '') {
        var flagSrc = $(".dropdown-item").find("span[value='EN']").closest(".dropdown-item").find("img").attr("src");
        $(".dropdown-menu .dropdown-item")
            .parents(".dropdown")
            .find(".btn")
            .html("<img style='margin-bottom: 5px;' src='" + flagSrc + "' width='20' alt='flag' class='me-1'> English ");
    } else if (Current_Language == 'TH') {
        var flagSrc = $(".dropdown-item").find("span[value='TH']").closest(".dropdown-item").find("img").attr("src");
        $(".dropdown-menu .dropdown-item")
            .parents(".dropdown")
            .find(".btn")
            .html("<img style='margin-bottom: 5px;' src='" + flagSrc + "' width='20' alt='flag' class='me-1'> Thai ");
    } else if (Current_Language == 'JP') {
        var flagSrc = $(".dropdown-item").find("span[value='JP']").closest(".dropdown-item").find("img").attr("src");
        $(".dropdown-menu .dropdown-item")
            .parents(".dropdown")
            .find(".btn")
            .html("<img style='margin-bottom: 5px;' src='" + flagSrc + "' width='20' alt='flag' class='me-1'> Japan ");
    }

}

function changeLanguage(element) {
    if (!$(element).hasClass("active")) {

        $(".dropdown-menu .dropdown-item").removeClass("active");
        $(element).addClass("active");

        var flagSrc = $(element).find("img").attr("src");
        var languageText = $(element).find("span").last().text();
        value_flag = $(element).find("span").attr("value");

        localStorage.setItem("selectedLanguage", value_flag);

        $(element)
            .parents(".dropdown")
            .find(".btn")
            .html("<img style='margin-bottom: 5px;' src='" + flagSrc + "' width='20' alt='flag' class='me-1'> " + languageText);
    }
}

if ($('#dropdownMenuButton1').length) {
    $(document).on("click", ".dropdown-menu .dropdown-item", function (e) {
        e.preventDefault();
        changeLanguage(this);
        changeLanguage_text_T2();

      

        onPrevPage2()

        pdfjsLib.getDocument(url).promise.then(function (pdfDoc_) {
            pdfDoc = pdfDoc_;
            document.getElementById('page_count').textContent = pdfDoc.numPages;

            renderPage(pageNum);
        });

    });
}


function changeLanguage_text_T2() {

    if (localStorage.selectedLanguage == 'EN') {

        $('#Htraining').text('Environmental Training 2025 ');
        $('#btn_Save').text('Click to take the test');
        $('#prev').text('❮ Prev');
        $('#next').text('Next ❯');
        $('#H_quiz').text('Environmental Training Quiz');
        $('#explain_txt').text('Instructions : Select only the one correct answer');
        $('#txt_Quiz').text('Quiz');

        $('#txt_Q1').text('1. NEC’s sustainability management aims to maximize corporate value by putting the NEC Way into practice.');
        $('#Y_Q1').text('Yes');
        $('#N_Q1').text('No');

        $('#txt_Q2').text('2. Climate change refers to the rise in the global average temperature caused by greenhouse gases, such as CO2 (carbon dioxide), and various consequences that the rising temperatures have on the Earth');
        $('#Y_Q2').text('Yes');
        $('#N_Q2').text('No');

        $('#txt_Q3').text('3. NEC has positioned its approach to environmental issues such as "carbon neutrality" and "climate change (decarbonization)" as one of the most important "materiality" issues in NEC Eco Action Plan 2025');
        $('#Y_Q3').text('Yes');
        $('#N_Q3').text('No');

        $('#txt_Q4').text('4. NEC aims to achieve net zero CO2 emissions (carbon neutrality) in its supply chain by 2040');
        $('#Y_Q4').text('Yes');
        $('#N_Q4').text('No');

        $('#txt_Q5').text('5. An environmental law violation can have a huge impact on business due to the suspension of shipment or other trouble');
        $('#Y_Q5').text('Yes');
        $('#N_Q5').text('No');

        $('#btn_Save_Quiz').text('Confirm answer');

    } else if (localStorage.selectedLanguage == 'TH') {

        $('#Htraining').text('การอบรมด้านสิ่งแวดล้อม ประจำปี 2568 ');
        $('#btn_Save').text('คลิกเพื่อทำแบบทดสอบ');
        $('#prev').text('❮ ก่อนหน้า');
        $('#next').text('ถัดไป ❯');
        $('#H_quiz').text('แบบทดสอบการอบรมด้านสิ่งแวดล้อม');
        $('#explain_txt').text('คำชี้แจง : ให้เลือกคำตอบที่ถูกต้องเพียงคำตอบเดียว');
        $('#txt_Quiz').text('คำถาม');

        $('#txt_Q1').text('1. การบริหารจัดการด้านความยั่งยืนของ NEC มุ่งมั่นในการเพิ่มคุณค่าขององค์กร โดยการนำแนวทางของ NEC มาปฎิบัติจริง');
        $('#Y_Q1').text('ใช่');
        $('#N_Q1').text('ไม่ใช่');

        $('#txt_Q2').text('2. การเปลี่ยนแปลงสภาพภูมิอากาศ หมายถึง การเพิ่มขึ้นของอุณหภูมิเฉลี่ยทั่วโลกที่เกิดจากก๊าซเรือนกระจก เช่น CO₂ (คาร์บอนไดออกไซด์) และผลกระทบต่าง ๆ ที่อุณหภูมิที่สูงขึ้นมีต่อโลก');
        $('#Y_Q2').text('ใช่');
        $('#N_Q2').text('ไม่ใช่');

        $('#txt_Q3').text('3. NEC ได้กำหนดแนวทางในการจัดการประเด็นด้านสิ่งแวดล้อม เช่น ‘ความเป็นกลางทางคาร์บอน’ และ ‘การเปลี่ยนแปลงสภาพภูมิอากาศ (การลดคาร์บอน)’ ให้เป็นหนึ่งในประเด็นสำคัญที่สุด (Materiality) ในแผน NEC Eco Action Plan 2025');
        $('#Y_Q3').text('ใช่');
        $('#N_Q3').text('ไม่ใช่');

        $('#txt_Q4').text('4. NEC ตั้งเป้าหมายที่จะบรรลุการปล่อยก๊าซคาร์บอนไดออกไซด์สุทธิเป็นศูนย์ (ความเป็นกลางทางคาร์บอน) ในห่วงโซ่อุปทานภายในปี 2040 ');
        $('#Y_Q4').text('ใช่');
        $('#N_Q4').text('ไม่ใช่');

        $('#txt_Q5').text('5. การละเมิดกฎหมายสิ่งแวดล้อมอาจส่งผลกระทบอย่างมากต่อธุรกิจ เนื่องจากการระงับการจัดส่งหรือปัญหาอื่น ๆ');
        $('#Y_Q5').text('ใช่');
        $('#N_Q5').text('ไม่ใช่');

        $('#btn_Save_Quiz').text('ยืนยันคำตอบ');

    } else if (localStorage.selectedLanguage == 'JP') {

        $('#Htraining').text('年次環境教育 2025 ');
        $('#btn_Save').text('テストを受けるためにクリック');
        $('#prev').text('❮ 前へ');
        $('#next').text('次 ❯');
        $('#H_quiz').text('環境トレーニングクイズ');
        $('#explain_txt').text('指示 ： 正しい答えを一つだけ選んでください');
        $('#txt_Quiz').text('クイズ');

        $('#txt_Q1').text('1. NECのサステナビリティ経営は、「NEC Way」を実践することで企業価値の最大化を目指します。');
        $('#Y_Q1').text('はい');
        $('#N_Q1').text('いいえ');

        $('#txt_Q2').text('2. 気候変動とは、CO2（二酸化炭素）などの温室効果ガスによって引き起こされる地球の平均気温の上昇と、気温上昇が地球に及ぼすさまざまな影響を指します。');
        $('#Y_Q2').text('はい');
        $('#N_Q2').text('いいえ');

        $('#txt_Q3').text('3. NECは、「NECエコアクションプラン2025」において、"carbon neutrality" and "climate change (decarbonization)" といった環境課題への取り組みを最重要課題の一つに位置付けています。');
        $('#Y_Q3').text('はい');
        $('#N_Q3').text('いいえ');

        $('#txt_Q4').text('4. NECは、2040年までにサプライチェーンにおけるCO2排出量実質ゼロ（carbon neutrality）の達成を目指しています。');
        $('#Y_Q4').text('はい');
        $('#N_Q4').text('いいえ');

        $('#txt_Q5').text('5. 環境法違反は、出荷停止やその他のトラブルにより事業に大きな影響を及ぼす可能性がある。');
        $('#Y_Q5').text('はい');
        $('#N_Q5').text('いいえ');

        $('#btn_Save_Quiz').text('回答を確認する');

    }


}