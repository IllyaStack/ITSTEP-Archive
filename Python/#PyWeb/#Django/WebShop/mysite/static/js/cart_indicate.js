$(document).ready(() =>{
    // Check Start:
    console.log('cart_indicate --> OK');

    // 1
    let userId = $('#user-id').val();
    console.log(`userId: ${userId}`);

    // 2
    if (userId == 'None'){
        userId = 0
    }
    console.log(`userId: ${userId}`);

    // 3
    $.ajax({
        url: '/cart/ajax_cart_indicate',
        data: `uid=${userId}`,
        success: (result) => {
            console.log('AJAX -> OK');
            console.log(result.message);
            console.log('Check Data:')
            // ->
            console.log('uid: ' + result.uid);
            console.log('pid: ' + result.pid);  
            console.log('price: ' + result.price);
            // ->
            $('#count').text(result.count);
            $('#_count').text(`Товарів у кошику: ${result.count} шт`);
            $('#_total').text(`ВАРТІСТЬ: ${result.price} $`);
        }
    })

});