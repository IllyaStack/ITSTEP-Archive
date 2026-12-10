from django.shortcuts import render
from django.http import JsonResponse
from .models import CartItem


def index_view(request):
    return render(request, 'cart/index.html', context={
            'title': 'Кошик',
            'page': 'index',
            'app': 'cart',
            'user_items': CartItem.objects.filter(user_id=request.user.id)
        })


def ajax_cart(request):
    response = dict()
    response['message'] = 'Hello from server!'

    uid = request.GET.get('uid')
    pid = request.GET.get('pid')
    price = request.GET.get('price')

    response['uid'] = uid
    response['pid'] = pid
    response['price'] = price

    # 1 - Create newitem for cart and save it in db:
    CartItem.objects.create(
        user_id=uid,
        product_id=pid,
        quantity=1,
        notes='-'
    )

    # 2 - Зчитуємо із бази список всіх айтемів даного користувача
    user_items = CartItem.objects.filter(user_id=uid)

    # 3 - Обчислюємо загальну вартість всіх айтемів даного користувача 
    total = 0.0
    for item in user_items:
        total += item.product.price

    # 4 - Записуємо дані у відповідь сервера:
    response['count'] = len(user_items)
    response['total'] = total 

    # 5 - Відправляємо дані клієнту: 
    return JsonResponse(response)


def ajax_cart_indicate(request):    
    response = dict()
    uid = request.GET.get('uid')

    user_items = CartItem.objects.filter(user_id=uid)

    total = 0.0
    for item in user_items:
        total += item.product.price

    response['count'] = len(user_items)
    response['total'] = total 

    return JsonResponse(response)