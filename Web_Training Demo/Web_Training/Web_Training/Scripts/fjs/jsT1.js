$(document).ready(function () {

    load_Language_login();
    Load_User_Status();
    changeLanguage_text_T1();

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


}



//------- PDF --------


var pdfDoc = null,
    pageNum = 1,
    pageRendering = false,
    pageNumPending = null,
    scale = 3,
    canvas = document.getElementById('the-canvas'),
    ctx = canvas.getContext('2d');

function renderPage(num) {
    pageRendering = true;
    pdfDoc.getPage(num).then(function (page) {

        var viewport = page.getViewport({ scale: scale });
        canvas.height = viewport.height;
        canvas.width = viewport.width;
        canvas.style.width = "100%";
        canvas.style.height = "100%";

        var renderContext = {
            canvasContext: ctx,
            viewport: viewport
        };


        var renderTask = page.render(renderContext);

        renderTask.promise.then(function () {
            pageRendering = false;
            if (pageNumPending !== null) {
                renderPage(pageNumPending);
                pageNumPending = null;
            }
        });
    });

    document.getElementById('page_num').textContent = num;
    ipage_num = num;
    ipage_count = pdfDoc.numPages

    if (ipage_num == ipage_count) {
        if (sEmp_Test_Status == "Y") {
            $('#btn_Save').hide();
        } else {
            $('#btn_Save').show();
        }
    } else {
        $('#btn_Save').hide();
    }
}

function queueRenderPage(num) {
    if (pageRendering) {
        pageNumPending = num;
    } else {
        renderPage(num);
    }
}

function onPrevPage() {
    if (pageNum <= 1) {
        return;
    }
    pageNum--;
    queueRenderPage(pageNum);
}
document.getElementById('prev').addEventListener('click', onPrevPage);

function onNextPage() {
    if (pageNum >= pdfDoc.numPages) {
        return;
    }
    pageNum++;
    queueRenderPage(pageNum);


}
document.getElementById('next').addEventListener('click', onNextPage);

pdfjsLib.getDocument(url).promise.then(function (pdfDoc_) {
    pdfDoc = pdfDoc_;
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
        changeLanguage_text_T1();

   
        onPrevPage2()

        pdfjsLib.getDocument(url).promise.then(function (pdfDoc_) {
            pdfDoc = pdfDoc_;
            document.getElementById('page_count').textContent = pdfDoc.numPages;

            renderPage(pageNum);
        });

    });
}


function changeLanguage_text_T1() {

    if (localStorage.selectedLanguage == 'EN') {

        $('#Htraining').text('Environmental Training 2024 ');
        $('#btn_Save').text('Click to take the test');
        $('#prev').text('❮ Prev');
        $('#next').text('Next ❯');
        $('#H_quiz').text('Environmental Training Quiz');
        $('#explain_txt').text('Instructions : Select only the one correct answer');
        $('#txt_Quiz').text('Quiz');

        $('#txt_Q1').text('1. NEC Eco Action Plan 2025 are reduce risks and environmental footprint, increase contributions through businesses and build foundations to promote environmental management.');
        $('#Y_Q1').text('Yes');
        $('#N_Q1').text('No');

        $('#txt_Q2').text('2. NEC aims to achieve net zero CO2 emissions(carbon neutrality) in its supply chain by 2040.');
        $('#Y_Q2').text('Yes');
        $('#N_Q2').text('No');

        $('#txt_Q3').text('3. NEC requires our suppliers to take measures against climate change and conply with environmental compliance in "Guideline for Responsible Business Conduct in Supply Chains"');
        $('#Y_Q3').text('Yes');
        $('#N_Q3').text('No');

        $('#txt_Q4').text('4. NEC Conporation have climate change countermeasures represent through ICT for mitigation about Reduce greenhouse gas emissions.');
        $('#Y_Q4').text('Yes');
        $('#N_Q4').text('No');

        $('#txt_Q5').text('5. NEC Group have control of part and material with supplier for reduce environment risks and compliance about chemical contamination in products');
        $('#Y_Q5').text('Yes');
        $('#N_Q5').text('No');

        $('#btn_Save_Quiz').text('Confirm answer');

    } else if (localStorage.selectedLanguage == 'TH') {

        $('#Htraining').text('การอบรมด้านสิ่งแวดล้อม ประจำปี 2567 ');
        $('#btn_Save').text('คลิกเพื่อทำแบบทดสอบ');
        $('#prev').text('❮ ก่อนหน้า');
        $('#next').text('ถัดไป ❯');
        $('#H_quiz').text('แบบทดสอบการอบรมด้านสิ่งแวดล้อม');
        $('#explain_txt').text('คำชี้แจง : ให้เลือกคำตอบที่ถูกต้องเพียงคำตอบเดียว');
        $('#txt_Quiz').text('คำถาม');

        $('#txt_Q1').text('1. แผนการปฏิบัติการด้านสิ่งแวดล้อมของ NEC ปี 2568 คือ ลดความเสี่ยงและผลกระทบต่อสิ่งแวดล้อม เพิ่มการมีส่วนร่วมผ่านภาคธุรกิจ และสร้างรากฐานการจัดการสิ่งแวดล้อม');
        $('#Y_Q1').text('ใช่');
        $('#N_Q1').text('ไม่ใช่');

        $('#txt_Q2').text('2. NEC ตั้งเป้าหมายที่จะลดการปล่อยก๊าซ คาร์บอนไดออกไซต์ สุทธิเป็นศูนย์ (ความเป็นกลางทางคาร์บอน) ในห่วงโซ่ทานภายในปี 2583');
        $('#Y_Q2').text('ใช่');
        $('#N_Q2').text('ไม่ใช่');

        $('#txt_Q3').text('3. NEC กำหนดให้ซัพพลายเออร์ของเราต้องใช้มาตรการต่อต้านการเปลี่ยนแปลงสภาพภูมิอากาศและปฏิบัติตามข้อกำหนดด้านสิ่งแวดล้อมตามเอกสาร "Guideline for Responsible Business Conduct in Supply Chains"');
        $('#Y_Q3').text('ใช่');
        $('#N_Q3').text('ไม่ใช่');

        $('#txt_Q4').text('4. NEC ได้นำมาตรการรับมือการเปลี่ยนแปลงสภาพภูมิอากาศผ่าน ICT เพื่อ "บรรเทา" ในการลดการเปลี่ยนแปลงสภาพภูมิอากาศ และ "ปรับตัว" เพื่อเตรียมรับมือกับภัยธรรมชาติ ที่จะเกิดขึ้น');
        $('#Y_Q4').text('ใช่');
        $('#N_Q4').text('ไม่ใช่');

        $('#txt_Q5').text('5. NEC Group ได้มีการควบคุมชิ้นส่วนหรือวัตถุดิบ จาก Supplier เพื่อลดความเสี่ยงด้านสิ่งแวดล้อมและการปฏิบัติตามกฏหมาย เรื่องสารเคมีปนเปื้ยนในผลิตภัณฑ์');
        $('#Y_Q5').text('ใช่');
        $('#N_Q5').text('ไม่ใช่');

        $('#btn_Save_Quiz').text('ยืนยันคำตอบ');

    } else if (localStorage.selectedLanguage == 'JP') {

        $('#Htraining').text('年次環境教育 2024 ');
        $('#btn_Save').text('テストを受けるためにクリック');
        $('#prev').text('❮ 前へ');
        $('#next').text('次 ❯');
        $('#H_quiz').text('環境トレーニングクイズ');
        $('#explain_txt').text('指示 ： 正しい答えを一つだけ選んでください');
        $('#txt_Quiz').text('クイズ');

        $('#txt_Q1').text('1. NECの2025年環境行動計画は、環境リスクと影響を軽減し、ビジネスセクターを通じた参加を強化し、環境管理の基盤を構築することです。');
        $('#Y_Q1').text('はい');
        $('#N_Q1').text('いいえ');

        $('#txt_Q2').text('2. NECは、2040年までにサプライチェーンでのCO2排出量ネットゼロ（カーボンニュートラル）を達成することを目指しています。');
        $('#Y_Q2').text('はい');
        $('#N_Q2').text('いいえ');

        $('#txt_Q3').text('3. NEC サプライヤーに対して、気候変動への対策を講じることと、環境規制に準拠することを求めています "Guideline for Responsible Business Conduct in Supply Chains"');
        $('#Y_Q3').text('はい');
        $('#N_Q3').text('いいえ');

        $('#txt_Q4').text('4. NEC 企業は、温室効果ガス排出削減に向けてICTを活用した気候変動対策を展開しています。');
        $('#Y_Q4').text('はい');
        $('#N_Q4').text('いいえ');

        $('#txt_Q5').text('5. NEC Group サプライヤーと協力して部品や材料を管理し、製品の化学物質汚染に関する環境リスクを削減し、規制遵守を図っています。');
        $('#Y_Q5').text('はい');
        $('#N_Q5').text('いいえ');

        $('#btn_Save_Quiz').text('回答を確認する');

    }


}