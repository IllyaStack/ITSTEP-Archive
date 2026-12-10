from django.shortcuts import render
from django.http import JsonResponse
from .models import CartItem


def ajax_cart(request):
    response = dict()
    response['message'] = 'Hello from server!'

    uid = request.GET.get('uid')
    pid = request.GET.get('pid')
    price = request.GET.get('price')

    response['uid'] = uid
    response['pid'] = pid
    response['price'] = price

    return JsonResponse(response)