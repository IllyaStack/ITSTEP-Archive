from django.urls import path
from .views import *

urlpatterns = [
    path('', index_view),
    path('ajax_cart', ajax_cart),
    path('ajax_cart_indicate', ajax_cart_indicate),
]