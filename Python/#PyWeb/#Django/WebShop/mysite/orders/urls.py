from django.urls import path, re_path
from .views import *

urlpatterns = [
    re_path(r'^bill/(?P<sel_list>[0-9\,]+)$', bill_view),
    re_path(r'^confirm/(?P<init_list>[0-9\,]+)$', confirm_view),
]