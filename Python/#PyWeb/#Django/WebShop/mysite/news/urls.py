from django.urls import path
from .views import *

urlpatterns = [
    path('', index_view),
    path('details/<int:news_id>/', details_view, name='details')
]