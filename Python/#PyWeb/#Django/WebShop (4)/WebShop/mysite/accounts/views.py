from django.shortcuts import render, redirect
from django.contrib.auth import login, logout, authenticate
from django.contrib.auth.models import User
from django.http import JsonResponse

def profile_view(request):
    return render(request, 'accounts/profile.html', context={
        'title': 'Профіль',
        'page': 'profile',
        'app': 'accounts'
    })


def report_view(request):
    return render(request, 'accounts/report.html', context={
        'title': 'Звіт',
        'page': 'report',
        'app': 'accounts'
    })


def signup_view(request):
    if request.method == 'GET':    
        return render(request, 'accounts/signup.html', context={
            'title': 'Реєстрація',
            'page': 'signup',
            'app': 'accounts'
        })
    elif request.method == 'POST':
        # 1
        login_x = request.POST.get('login')
        pass1_x = request.POST.get('pass1')
        email_x = request.POST.get('email')

        # 2
        user = User.objects.create_user(login_x, email_x, pass1_x)
        user.save()

        # 3
        if user is None:
            color = 'red'
            message = 'В реєстрації відмовлено!'
        else:
            color = 'green'
            message = 'Реєстрація успіно завершена!'

        # 4
        return render(request, 'accounts/report.html', context={
            'title': 'Звіт про реєстрацію',
            'page': 'report',
            'app': 'accounts',
            'color': color,
            'message': message
        })


def signin_view(request):
    if request.method == 'GET':    
        return render(request, 'accounts/signin.html', context={
            'title': 'Авторизація',
            'page': 'signin',
            'app': 'accounts'
        })
    elif request.method == 'POST':
        # 1
        login_x = request.POST.get('login')
        pass1_x = request.POST.get('pass1')

        # 2
        user = authenticate(request, username=login_x, password=pass1_x)

        # 3
        if user is None:
            color = 'red'
            message = 'Користувач не знайдений!'
        else:
            login(request, user)
            return redirect('/')

        # 4
        return render(request, 'accounts/report.html', context={
            'title': 'Звіт про реєстрацію',
            'page': 'report',
            'app': 'accounts',
            'color': color,
            'message': message
        })
    

def signout_view(request):

    logout(request)
    return redirect('/')


def ajax_reg(request):
    response = dict()
    login_y = request.GET.get('login')
    try:
        User.objects.get(username=login_y)
        response['message'] = 'Taken'
    except User.DoesNotExist:
        response['message'] = 'Free'
    return JsonResponse(response)


def ajax_reg2(request):
    response = dict()
    email_y = request.GET.get('email')
    try:
        User.objects.get(email=email_y)
        response['message'] = 'Taken'
    except User.DoesNotExist:
        response['message'] = 'Free'
    return JsonResponse(response)