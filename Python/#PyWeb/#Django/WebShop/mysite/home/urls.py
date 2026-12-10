from django.urls import path
from .views import *

urlpatterns = [
    path('', index_view),
    path('contacts', contacts_view),
    path('about', about_view),
]