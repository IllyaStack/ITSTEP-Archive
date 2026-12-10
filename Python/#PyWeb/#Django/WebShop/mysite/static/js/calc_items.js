$(document).ready(()=>{
    // 1
    console.log('calc_items.js -> OK');

    // 2
    const doCalculate = () =>{
        // 2.1.
        let checkedCells = $('.check:checked');
        let totalPrice = 0.0;
        let selIdList = '';

        // 2.2.
        for (let cell of checkedCells){
            let parentRow = $(cell).parent().parent();
            totalPrice += parseFloat($(parentRow).find('td.price-cell').text());
            selIdList += $(parentRow).find('td.id-cell > input').val() + ', ';
        }
        selIdList+=totalPrice;

        // 2.3.
        console.log(`totalPrice: ${totalPrice}\n selIdList: ${selIdList}`);
        $('#total').text(`${totalPrice.toFixed(2)} $`);
        $('#order-btn').attr('href', `/orders/bill/${selIdList}`);
    };

    // 3 
    doCalculate();
    
    // 4
    $('.check').click(()=>{
        doCalculate();
    });
});