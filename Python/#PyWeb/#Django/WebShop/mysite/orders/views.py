from django.shortcuts import render
from cart.models import CartItem
from orders.models import Order, OrderItem
from django.core.mail import send_mail
from datetime import datetime


def bill_view(request, sel_list:str):
    # 1
    sel_list_str = sel_list.replace(' ', '').split(',')                   # ['1', '2', '3', '1500']
    sel_list_num = [int(x.strip()) for x in sel_list_str[:-1]]            # [1, 2, 3]
    total_price = int(sel_list_str[-1].strip())                           # 1500

    # 2
    print(sel_list_str)
    print(sel_list_num)
    print(total_price)

    # 3
    final_list = []
    for item_id in sel_list_num:
        cart_item = CartItem.objects.get(id=item_id)
        final_list.append({
            'product_name': cart_item.product.name,
            'category_name': cart_item.product.category.name,
            'product_price': cart_item.product.price,
            'product_photo': cart_item.product.photo,
        })

    # 4
    return render(request, 'orders/bill.html', context={
            'title': 'Рахунок',
            'page': 'bill',
            'app': 'orders',
            'total_price': total_price,
            'final_list': final_list,
            'init_list': sel_list
        })


def confirm_view(request, init_list:str):
    # 1 =============================================================
    if request.method == 'GET':
        return render(request, 'orders/confirm.html', context={
                'title': 'Підтвердження Рахунку',
                'page': 'confirm',
                'app': 'orders',
                'init_list': init_list
            })
    
    # 2 =============================================================
    elif request.method == 'POST':
        email = request.POST.get('email')
        now = datetime.now()
        timestamp = now.strftime('%Y-%m-%d %H:%M:%S.%f')
        # -> 
        new_order = Order.objects.create(
            title=f'{request.user.username}/{timestamp}',
            user_id=request.user.id,
            first_name=request.POST.get('first_name'),
            last_name=request.POST.get('last_name'),
            email=email,
            address=request.POST.get('address'),
            city=request.POST.get('city'),
            country=request.POST.get('country'),
            zip_code=request.POST.get('zip_code'),
            phone=request.POST.get('phone'),
            notes=request.POST.get('notes')
        )
        # -> 
        new_order_id = new_order.pk

        # 3 =============================================================
        sel_list_str = init_list.split(',')       
        sel_list_num = [int(x) for x in sel_list_str[:-1]]   
        total_price = int(sel_list_str[-1])  
        info_list = []
        # ->
        for item_id in sel_list_num:
            cart_item = CartItem.objects.get(id=item_id)
            info_list.append({
                'product_name': cart_item.product.name,
                'category_name': cart_item.product.category.name,
                'product_price': cart_item.product.price,
            })
            # -> 
            OrderItem.objects.create(
                order_id=new_order_id,
                product_id=cart_item.product.id
            )
            # ->
            cart_item.delete()

        # 4 =============================================================
        subject = 'Повідомлення про замовлення на сайті WebShop'
        body = f'''
            <h2>{subject}</h2>
            <hr />
            <h3 style="color: purple">Ви підтвердили замовлення наступних товарів: </h3>
            <h4>
            <ol>
        '''
        # ->
        for item in info_list:
            body += f'''
                <li>{item.get('product_name')} / {item.get('category_name')} - {item.get('product_price')} $</li>
            '''
        # ->
        body += f'''
            </ol>
            </h4>
            <hr />
            <h3>Загальна сума до сплати: <span style="color: red">{total_price} $</span></h3>
        '''

        # 5 =============================================================
        result = send_mail(subject, '', 'webshop@gmail.com', [email], fail_silently=False, html_message=body)
        if result == True:
            return render(request, 'orders/thanks.html', context={
                'title': 'Подяка',
                'page': 'thanks',
                'app': 'orders',
                'email': email
            })
        # ->
        else:
            return render(request, 'orders/failed.html', context={
                'title': 'Помилка',
                'page': 'failed',
                'app': 'orders'
            })
