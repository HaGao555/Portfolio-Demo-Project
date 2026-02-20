

//-------------------------------------------------------- โหลด -------------------------------------------------------------

$(document).ready(function () {

    $('#myLoader').hide();
    load_Language_Forgot()
    changeLanguage_text_Forgot();

});

//------------- go page ---------------

function Go_Page_Forgot(pages) {

    $('#myLoader').show();

    if (pages == 'Login') {

        window.location.href = registerUrl;

    }


}

//-------------------------------------------------------- เปลี่ยนภาษา -------------------------------------------------------------

function load_Language_Forgot() {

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
        changeLanguage_text_Forgot();
    });
}

function changeLanguage_text_Forgot() {

    if (localStorage.selectedLanguage == 'EN') {

        $('#txt_sup_header').text('Forgot your password ?');
        $('#text_contact').text('Please contact SI 4140.');
        $('#txt_sign').text('Sign In');
        $('#txt_to_sign').text('Remember your password ?');


    } else if (localStorage.selectedLanguage == 'TH') {

        $('#txt_sup_header').text('ลืมรหัสผ่านใช่หรือไม่ ?');
        $('#text_contact').text('กรุณาติดต่อ SI 4140.');
        $('#txt_sign').text('เข้าสู่ระบบ');
        $('#txt_to_sign').text('จำจำรหัสผ่านได้แล้วใช่หรือไม่ ?');

    } else if (localStorage.selectedLanguage == 'JP') {

        $('#txt_sup_header').text('パスワードをお忘れですか ?');
        $('#text_contact').text('お問い合わせください SI 4140.');
        $('#txt_sign').text('サインイン');
        $('#txt_to_sign').text('パスワードを覚えておいてください ?');

    }


}







