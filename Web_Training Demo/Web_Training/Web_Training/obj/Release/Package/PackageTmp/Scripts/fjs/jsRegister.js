

//-------------------------------------------------------- โหลด -------------------------------------------------------------

$(document).ready(function () {

    $('#myLoader').hide();
    load_Language_Regis()
    changeLanguage_text_Register();

});

//------------- go page ---------------

function Go_Page_Register(pages) {

    $('#myLoader').show();

    if (pages == 'Login') {

        window.location.href = registerUrl;

    }


}

//-------------------------------------------------------- New_Register -------------------------------------------------------------

$('#exampleEmpNo').on('click', function () {
    $('#txt_emp_alert').hide();
});
$('#exampleInputPassword1').on('click', function () {
    $('#txt_pass_alert').hide();
}); 

function New_Register() {

    var rg_emp_no = $('#exampleEmpNo').val().trim();
    var rg_password = $('#exampleInputPassword1').val().trim();
    var rg_create_by = $('#exampleEmpNo').val().trim();

    var en_pass = rg_emp_no.trim() + rg_password.trim();
    var encode_sPassLogin = btoa(unescape(encodeURIComponent(en_pass.trim())));

    var data = {
        encode_sPassLogin: encode_sPassLogin,
        rg_emp_no: rg_emp_no,
        rg_password: rg_password,
        rg_create_by: rg_create_by
    };

    if (!rg_emp_no || !rg_password) {

        if (!rg_emp_no) {
            $('#txt_emp_alert').show();
        } 
        if (!rg_password) {
            $('#txt_pass_alert').show();
        } 

    } else {

        $.ajax({
            type: "GET",
            url: Get_User_Check_CT,
            data: { rg_emp_no: rg_emp_no },
            dataType: "json",
            contentType: "application/json",
            success: function (model) {

                ctCUser = model.User_Cs_ct;

                if (ctCUser.length == 0) {
                    if (localStorage.selectedLanguage == 'EN') {
                        $('#txt_emp_alert').text('Employee ID is invalid !').show();
                    } else if (localStorage.selectedLanguage == 'TH') {
                        $('#txt_emp_alert').text('รหัสพนักงานไม่ถูกต้อง !').show();
                    } else if (localStorage.selectedLanguage == 'JP') {
                        $('#txt_emp_alert').text('社員証が間違っています !').show();
                    }
                } else {

                    $('#txt_emp_alert').hide();

                    $.ajax({
                        type: "GET",
                        url: Get_User_Check,
                        data: { rg_emp_no: rg_emp_no },
                        dataType: "json",
                        contentType: "application/json",
                        success: function (model) {
                            console.log("succcc", model);

                            CUser = model.User_Cs;
                            console.log("CUser", CUser);

                            if (!rg_emp_no.trim()) {

                                $('#rg_div_text_alert').show();

                            } else if (CUser.length > 0) {

                                if (localStorage.selectedLanguage == 'EN') {
                                    $('#txt_emp_alert').text('This employee code already exists in the system !').show();
                                } else if (localStorage.selectedLanguage == 'TH') {
                                    $('#txt_emp_alert').text('มีรหัสพนักงานนี้ในระบบแล้ว !').show();
                                } else if (localStorage.selectedLanguage == 'JP') {
                                    $('#txt_emp_alert').text('この従業員 ID はシステムにすでに存在します。 !').show();
                                }

                            } else {

                                $('#myLoader').show();

                                $.ajax({
                                    type: "POST",
                                    url: save_rgUser_new,
                                    data: data,
                                    dataType: "json",
                                    contentType: "application/x-www-form-urlencoded",
                                    success: function (model) {

                                        $('#myLoader').hide();

                                        var text_header, text_main,Con_text,Can_text
                                        if (localStorage.selectedLanguage == 'EN') {
                                            text_header = 'Congratulations, you are now a member !'
                                            text_main = 'Do you want to sign in ? '
                                            Con_text = 'OK'
                                            Can_text = 'Not yet'
                                        } else if (localStorage.selectedLanguage == 'TH') {
                                            text_header = 'ยินดีด้วย คุณได้เป็นสมาชิกแล้ว !'
                                            text_main = 'คุณต้องการเข้าสู่ระบบหรือไม่ ?'
                                            Con_text = 'ตกลง'
                                            Can_text = 'ยังก่อน'
                                        } else if (localStorage.selectedLanguage == 'JP') {
                                            text_header = 'おめでとうございます。メンバーになりました !'
                                            text_main = 'ログインしますか ?'
                                            Con_text = '同意する'
                                            Can_text = 'まだ'
                                        }

                                        document.cookie = "Employee_No=" + $('#exampleEmpNo').val() + ";";
                                        document.cookie = "Password=" + $('#exampleInputPassword1').val() + ";";

                                        Swal.fire({
                                            title: text_header,
                                            text: text_main,
                                            icon: "success",
                                            showCancelButton: true,
                                            confirmButtonColor: "#3085d6",
                                            cancelButtonColor: "#d33",
                                            confirmButtonText: Con_text,
                                            cancelButtonText: Can_text,
                                        }).then((result) => {
                                            if (result.isConfirmed) {
                                                Go_Page_Register('Login');
                                                
                                            }
                                        });

                                    },
                                    error: function (xhr, status, error) {
                                        $('#myLoader').hide();
                                        Swal.fire({
                                            title: 'เกิดข้อผิดพลาด!',
                                            text: 'ลงทะเบียน ล้มเหลว',
                                            icon: 'error'
                                        });
                                    }
                                });
                            }
                        }
                    });
                }
            }
        });
    }
}


//-------------------------------------------------------- เปลี่ยนภาษา -------------------------------------------------------------

function load_Language_Regis() {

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
        changeLanguage_text_Register();
    });
}

function changeLanguage_text_Register() {

    if (localStorage.selectedLanguage == 'EN') {

        $('#txt_sup_header').text('Welcome new members');
        $('#txt_Emp_No').text('Emp No.');
        $('#txt_pass').text('Password (Setup : 1234)');
        $('#txt_Regis').text('Register');
        $('#txt_sign').text('Sign In');
        $('#txt_to_sign').text('Already have an Account ?');

        $('#txt_pass_alert').text('Please enter your password !');
        $('#txt_emp_alert').text('Please enter your employee code !');

    } else if (localStorage.selectedLanguage == 'TH') {

        $('#txt_sup_header').text('ยินดีต้อนรับ สมาชิกใหม่');
        $('#txt_Emp_No').text('รหัสพนักงาน');
        $('#txt_pass').text('รหัสผ่าน (Setup : 1234)');
        $('#txt_Regis').text('สมัครสมาชิก');
        $('#txt_sign').text('เข้าสู่ระบบ');
        $('#txt_to_sign').text('มีบัญชีอยู่แล้ว ?');

        $('#txt_emp_alert').text('กรุณาระบุ รหัสพนักงาน !');
        $('#txt_pass_alert').text('กรุณาระบุ รหัสผ่าน !');

    } else if (localStorage.selectedLanguage == 'JP') {

        $('#txt_sup_header').text('新メンバーを歓迎します');
        $('#txt_Emp_No').text('従業員ID');
        $('#txt_pass').text('パスワード (Setup : 1234)');
        $('#txt_Regis').text('登録する');
        $('#txt_sign').text('ログイン');
        $('#txt_to_sign').text('すでにアカウントをお持ちの場合 ?');

        $('#txt_pass_alert').text('パスワードを入力してください !');
        $('#txt_emp_alert').text('従業員コードを入力してください !');

    }


}


