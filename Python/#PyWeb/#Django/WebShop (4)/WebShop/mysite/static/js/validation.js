$(document).ready(() =>{
    // 1
    console.log('validation.js -> OK');

    // 2
    let loginIsCorrect = false;
    let pass1IsCorrect = false;
    let pass2IsCorrect = false;
    let emailIsCorrect = false;
    
    // 3
    // 3.1.
    $('#login').blur(() =>{
        let loginX = $('#login').val();
        let loginRegExp = /^[a-zA-Z][a-zA-Z0-9_\-]{5,15}$/;
        if (loginRegExp.test(loginX)){
            // Перевірка зайнятості логіна:
            $.ajax({
                url: '/accounts/ajax_reg',
                data: 'login=' + loginX,
                success: (result) =>{
                    console.log(result);
                    if(result.message === 'Taken') {
                        console.log('FAILED');
                        $('#login-err').text('This login is already taken(')
                        loginIsCorrect = false
                    }else{
                        console.log('OK');
                        loginIsCorrect = true; 
                        $('#login-err').text('')
                    }
                }
            });
        }else{
            console.log('FAILED');
            loginIsCorrect = false; 
            $('#login-err').text('Mistake format login pastment ...')
        }
    });

    // 3.2.
    $('#pass1').blur(() =>{
        let pass1X = $('#pass1').val();
        let passRegExp = /^(?=.*[a-z])(?=.*[A-Z])(?=.*[0-9])[a-zA-Z0-9_\-]{8,}$/;
        if (passRegExp.test(pass1X)){
            console.log('OK');
            pass1IsCorrect = true; 
            $('#pass1-err').text('')
        }else{
            console.log('FAILED');
            pass1IsCorrect = false; 
            $('#pass1-err').text('Mistake format password pastment ...')
        }
    });

    // 3.3.
    $('#pass2').blur(() =>{
        let pass1X = $('#pass1').val();
        let pass2X = $('#pass2').val();
        if (pass2X === pass1X){
            console.log('OK');
            pass2IsCorrect = true; 
            $('#pass2-err').text('')
        }else{
            console.log('FAILED');
            pass2IsCorrect = false; 
            $('#pass2-err').text('Mistake format password pastment ...')
        }
    });

    // 3.4.
    $('#email').blur(() =>{
        let emailX = $('#email').val();
        let emailRegExp = /^([a-z0-9_-]+\.)*[a-z0-9_-]+@[a-z0-9_-]+(\.[a-z0-9_-]+)*\.[a-z]{2,6}$/;
        if (emailRegExp.test(emailX)){
            // Перевірка зайнятості email:
            $.ajax({
                url: '/accounts/ajax_reg2',
                data: 'email=' + emailX,
                success: (result) =>{
                    console.log(result);
                    if(result.message === 'Taken') {
                        console.log('FAILED');
                        $('#email-err').text('This email is already taken(')
                        emailIsCorrect = false
                    }else{
                        console.log('OK');
                        emailIsCorrect = true; 
                        $('#email-err').text('')
                    }
                }
            });
        }else{
            console.log('FAILED');
            emailIsCorrect = false; 
            $('#email-err').text('Mistake format email pastment ...')
        }
    });

    // Summary:
    $('#submit-btn').click(() => {
        //event.preventDefault();
        console.log('submit-btn -> Click');
        // ->
        if (loginIsCorrect && pass1IsCorrect && pass2IsCorrect && emailIsCorrect)
        {
            $('#form1').attr('onsubmit', 'return true');
        }else{
            $('#form1').attr('onsubmit', 'return false');
            alert('Incorrect data!\nTry again!')
        }
    });
});