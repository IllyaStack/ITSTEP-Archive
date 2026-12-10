$(document).ready(() => {
    // Check Start:
    console.log('cart --> OK');

    // Key Event:
    $('#catalog').on('click', '.add-to-cart-btn', (event) => {
        // 1
        console.log('add-to-cart-btn --> OK');

        // 2
        let userId = $('#user-id').val();
        console.log('userId: ' + userId);

        // 3 
        if (userId == 'None'){
            alert('Для використання кошику Ви повинні аторизуватися!');
        }else{
            // 4
            let productId = $(event.target).prev().val();
            console.log('productId: ' + productId);

            // 5 
            let productPrice = parseFloat($(event.target).parent().prev().find('h4').text());
            console.log('productPrice: ' + productPrice);

            // 6
            $.ajax({
                url: '/cart/ajax_cart',
                data: `uid=${userId}&pid=${productId}&price=${productPrice}`,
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
                    // ->
                    alert('Товар успішно доданий до кошика!');
                }
            });
        }
    }); 
});