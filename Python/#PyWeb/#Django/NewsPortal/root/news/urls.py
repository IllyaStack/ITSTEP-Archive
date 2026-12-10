from django.urls import path
from .views import *

urlpatterns = [
    path('', index),
    path('create', create),
    path('delete', delete),
    path('details', details), 
    path('update', update),
    path('index', index),
]