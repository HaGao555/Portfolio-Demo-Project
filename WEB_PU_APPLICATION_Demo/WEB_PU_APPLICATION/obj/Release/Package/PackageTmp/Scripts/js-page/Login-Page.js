$(document).ready(function () {

})

function LoginWebPu() {

    const config = document.getElementById("page-config");

    const urlRegister = config.dataset.urlRegister;       // data-url-register
    const urlLogin = config.dataset.urlLogin;             // data-url-login
    const urlRedirect_Home = config.dataset.urlRedirectHome; // data-url-redirect-home

    let username = $('[name=username]').val();
    let password = $('[name=password]').val();

    const errors = {};

    if ($('[name="username"]').val().trim() === '') {
        errors.username = 'กรุณากรอกชื่อผู้ใช้';
    }

    if ($('[name="password"]').val().trim() === '') {
        errors.password = 'กรุณากรอกรหัสผ่าน';
    }

    if (Object.keys(errors).length > 0) {
        showInputTooltip(errors);
        return;
    }

    const data = {
        Username: username,
        Password: password
    };


    if (Object.keys(errors).length == 0) {
        showLoader();

        $.ajax({
            url: urlLogin,
            method: "POST",
            contentType: "application/json",
            data: JSON.stringify(data),
            beforeSend: function () {
                showLoader();
            },
            success: function (result) {
                hideLoader();

                if (result.success) {
                    localStorage.setItem("authToken", result.token);
                    localStorage.setItem("emp_name", result.emp_name);
                    RedirectPage(urlRedirect_Home);
                } else {
                    Toast.fire({
                        icon: "error",
                        title: result.message || 'เกิดข้อผิดพลาดที่ไม่ทราบสาเหตุ'
                    });
                }
            },
            error: function (xhr, status, error) {
                hideLoader();

                Swal.fire({
                    icon: 'error',
                    title: 'เกิดข้อผิดพลาด',
                    text: 'ไม่สามารถเชื่อมต่อกับเซิร์ฟเวอร์ได้ เนื่องจาก \n' + (xhr.responseText || error),
                    confirmButtonText: 'ตกลง'
                });
            }
        });

    }
}

var Toast = Swal.mixin({
    toast: true,
    position: "top-end",
    showConfirmButton: false,
    timer: 2000,
    timerProgressBar: true,
    customClass: {
        popup: 'custom-toast'
    },
    didOpen: (toast) => {
        toast.onmouseenter = Swal.stopTimer;
        toast.onmouseleave = Swal.resumeTimer;
    },
});


$(`[name="username"], [name="password"]`).on('keydown', function (e) {
    if (e.key === 'Enter') {
        e.preventDefault();
        LoginWebPu();
    }
});

$(`[name="email"]`).on('keydown', function (e) {
    if (e.key === 'Enter') {
        e.preventDefault();
        SendEmailForResetPassword();
    }
});

$(`[name="Regis_Username"], [name="Regis_Password"], [name="Regis_Confirm_Password"], [name="Regis_EmployeeNo"]`).on('keydown', function (e) {
    if (e.key === 'Enter') {
        e.preventDefault();
        RegisterWebPu();
    }
});

function ResetInputLogin() {

    $('[name=Regis_Username]').val('').trigger('change');
    $('[name=Regis_Password]').val('').trigger('change');
    $('[name=Regis_Confirm_Password]').val('').trigger('change');
    $('[name=Regis_EmployeeNo]').val('').trigger('change');

    $('#CheckBoxConditionPrivacy').prop('checked', false);

}

$(`[name="email"], [name="username"], [name="password"], [name="Regis_Username"], [name="Regis_Password"], [name="Regis_Confirm_Password"], [name="Regis_EmployeeNo"]`).on('click', function () {
    $('.alert').hide();
    $(this).siblings('.input-icon-custom').hide();
});

$(`[name="email"], [name="username"], [name="password"], [name="Regis_Username"], [name="Regis_Password"], [name="Regis_Confirm_Password"], [name="Regis_EmployeeNo"]`).on('blur', function () {
    const $input = $(this);
    const val = $input.val().trim();

    if (val === '') {
        $input.siblings('.input-icon-custom').show();

        let text = '';
        if ($input.attr('name') === 'username') {
            text = 'กรุณากรอกชื่อผู้ใช้';
        } else if ($input.attr('name') === 'password') {
            text = 'กรุณากรอกรหัสผ่าน';
        } else if ($input.attr('name') === 'Regis_Username') {
            text = 'กรุณากรอกชื่อผู้ใช้';
        } else if ($input.attr('name') === 'Regis_Password') {
            text = 'กรุณากรอกรหัสผ่าน';
        } else if ($input.attr('name') === 'Regis_Confirm_Password') {
            text = 'กรุณายืนยันรหัสผ่าน';
        } else if ($input.attr('name') === 'Regis_EmployeeNo') {
            text = 'กรุณากรอกรหัสพนักงาน';
        } else if ($input.attr('name') === 'email') {
            text = 'กรุณากรอกอีเมลล์';
        }

        // ลบ tooltip เดิมของ input นี้ก่อน (ป้องกันซ้อน)
        $input.siblings('.validation-tooltip').remove();
        // สร้าง tooltip ใหม่แนบกับ input
        const $tooltip = $('<div class="tooltip-box validation-tooltip"></div>').text(text);
        $input.parent().append($tooltip); // หรือใช้ after() ได้เช่นกัน

        // คำนวณตำแหน่ง tooltip ออกไปทางขวา
        const offset = $input.position();
        const inputHeight = $input.outerHeight();

        $tooltip.css({
            top: offset.top + inputHeight / 2 - $tooltip.outerHeight() / 2,
            left: $input.outerWidth() + 10,
            position: 'absolute'
        }).fadeIn(200);

        // ซ่อนหลัง 3 วิ
        setTimeout(() => {
            $tooltip.fadeOut(200, function () {
                $tooltip.fadeOut(200);
            });
        }, 3000);
    }
});

$(`[name="Regis_Password"]`).on('keyup', function () {
    const $input = $(this);
    const val = $input.val();

    // ฟังก์ชันประเมินความแข็งแรงรหัสผ่าน
    function checkPasswordStrength(password) {
        let score = 0;

        if (password.length >= 8) score++;
        if (/[A-Z]/.test(password)) score++;
        if (/[0-9]/.test(password)) score++;
        if (/[^A-Za-z0-9]/.test(password)) score++;

        if (score <= 1) return { level: 'รหัสผ่านไม่ปลอดภัย', bg: '#ffe5e5', text: '#a30000', border: '#ff9999', shadow: 'rgba(255, 0, 0, 0.2)' };
        if (score === 2) return { level: 'รหัสผ่านค่อนข้างปลอดภัย', bg: '#fff4e5', text: '#b36b00', border: '#ffc266', shadow: 'rgba(255, 165, 0, 0.2)' };
        return { level: 'รหัสผ่านปลอดภัย', bg: '#e5ffe5', text: '#006600', border: '#99ff99', shadow: 'rgba(0, 255, 0, 0.2)' };
    }

    // ลบ tooltip เดิมก่อน
    $input.siblings('.validation-tooltip').remove();

    if (val.trim() !== '') {
        const strength = checkPasswordStrength(val);

        // สร้าง tooltip ใหม่
        const $tooltip = $('<div class="tooltip-box validation-tooltip"></div>')
            .text(strength.level)
            .css({
                background: strength.bg,
                color: strength.text,
                border: `1px solid ${strength.border}`,
                boxShadow: `0 4px 10px ${strength.shadow}, 0 2px 4px ${strength.shadow}`
            });

        $input.parent().append($tooltip);

        // คำนวณตำแหน่ง tooltip
        const offset = $input.position();
        const inputHeight = $input.outerHeight();

        $tooltip.css({
            top: offset.top + inputHeight / 2 - $tooltip.outerHeight() / 2,
            left: $input.outerWidth() + 10,
            position: 'absolute'
        }).fadeIn(200);

        setTimeout(() => {
            $tooltip.fadeOut(200, () => $tooltip.remove());
        }, 3000);
    }
});



function showInputTooltip(data) {
    // ลบ tooltip ของทุก input ก่อน
    $('.validation-tooltip').remove();

    for (const fieldName in data) {
        const message = data[fieldName];
        const $input = $(`[name="${fieldName}"]`);
        $input.siblings('.input-icon-custom').show();
        if ($input.length) {
            const $tooltip = $('<div class="tooltip-box validation-tooltip"></div>').text(message);

            // append ใน parent ของ input
            $input.parent().append($tooltip);

            // ใช้ตำแหน่ง relative กับ parent
            const pos = $input.position();
            $tooltip.css({
                position: 'absolute',
                top: pos.top + $input.outerHeight() / 2 - $tooltip.outerHeight() / 2,
                left: pos.left + $input.outerWidth() + 10,
                zIndex: 99
            }).fadeIn(200);

            // ซ่อนหลัง 3 วิ
            setTimeout(() => {
                $tooltip.fadeOut(200, () => $tooltip.remove());
            }, 3000);
        }
    }
}

function SendEmailForResetPassword() {

    let email = $('[name=email]').val();

    const errors = {};

    if ($('[name="email"]').val().trim() === '') {
        errors.email = 'กรุณากรอกอีเมลล์';
    }

    if (Object.keys(errors).length > 0) {
        showInputTooltip(errors);
        return;
    }

}

function RegisterWebPu() {

    const config = document.getElementById("page-config");

    const urlRegister = config.dataset.urlRegister;       // data-url-register
    const urlLogin = config.dataset.urlLogin;             // data-url-login
    const urlRedirect_Home = config.dataset.urlRedirectHome; // data-url-redirect-home

    let username = $('[name=Regis_Username]').val();
    let password = $('[name=Regis_Password]').val();
    let confirm_password = $('[name=Regis_Confirm_Password]').val();
    let employeeno = $('[name=Regis_EmployeeNo]').val();

    const data = {
        EmployeeNo: employeeno,
        Username: username,
        Password: password,
        ConfirmPassword: confirm_password
    };

    const errors = {};

    if ($('[name="Regis_Username"]').val().trim() === '') {
        errors.Regis_Username = 'กรุณากรอกชื่อผู้ใช้';
    }

    if ($('[name="Regis_Password"]').val().trim() === '') {
        errors.Regis_Password = 'กรุณากรอกรหัสผ่าน';
    }

    if ($('[name="Regis_Confirm_Password"]').val().trim() === '') {
        errors.Regis_Confirm_Password = 'กรุณายืนยันรหัสผ่าน';
    }

    if ($('[name="Regis_EmployeeNo"]').val().trim() === '') {
        errors.Regis_EmployeeNo = 'กรุณากรอกรหัสพนักงาน';
    }

    if (Object.keys(errors).length > 0) {
        showInputTooltip(errors);
        return;
    }

    let checkConditionPrivacy = $('#CheckBoxConditionPrivacy').prop('checked') ? 'Y' : 'N';

    if (checkConditionPrivacy == 'N') {
        Toast.fire({
            icon: "warning",
            title: 'กรุณายอมรับเงื่อนไขและความเป็นส่วนตัว',
        });
        return;
    }

    if (checkConditionPrivacy == 'Y' && Object.keys(errors).length == 0) {
        showLoader();

        $.ajax({
            url: urlRegister, 
            method: "POST",
            contentType: "application/json",
            data: JSON.stringify(data),
            beforeSend: function () {
                showLoader();
            },
            success: function (result) {
                hideLoader();

                if (result.success) {
                    Toast.fire({
                        icon: "success",
                        title: 'สร้างบัญชีเรียบร้อยแล้ว',
                    });

                    ResetInputLogin();

                    $('#registerForm').hide();
                    $('#loginForm').show();

                    $('[name=username]').val(data.Username);
                    $('[name=password]').val(data.Password);

                } else {
                    let message = '';
                    if (result.errors) {
                        message = Object.values(result.errors).flat().join('\n');
                    } else if (result.message) {
                        message = result.message;
                    } else {
                        message = 'เกิดข้อผิดพลาดที่ไม่ทราบสาเหตุ';
                    }

                    Swal.fire({
                        icon: 'error',
                        title: 'ล้มเหลว',
                        text: message,
                        confirmButtonText: 'ตกลง'
                    });
                }
            },
            error: function (xhr, status, error) {
                hideLoader();

                Toast.fire({
                    icon: "error",
                    title: 'ไม่สามารถเชื่อมต่อกับเซิร์ฟเวอร์ได้',
                });
            }
        });
    }
}
