from django.shortcuts import render


def index(request):
    data = dict()
    data['title'] = 'Головна'
    return render(request, 'home/index.html', context=data)


def contacts(request):
    data = dict()
    data['title'] = 'Контакти'
    return render(request, 'home/contacts.html', context=data)


def about(request):
    data = dict()   
    data['title'] = 'Про сайт'
    return render(request, 'home/about.html', context=data)
