from django.urls import path
from .views import *

urlpatterns = [
    path('signout', signout_view),
    path('profile', profile_view),
    path('report', report_view),
    path('signup', signup_view),
    path('signin', signin_view),
    path('ajax_reg', ajax_reg),
    path('ajax_reg2', ajax_reg2),
]