from django.shortcuts import render


def index_view(request):
    data = dict()
    data['title'] = 'Головна'
    data['page'] = 'index'
    data['app'] = 'home'
    return render(request, 'home/index.html', context=data)


def about_view(request):
    data = dict()
    data['title'] = 'Про сайт'
    data['page'] = 'about'
    data['app'] = 'home'
    return render(request, 'home/about.html', context=data)


def contacts_view(request):
    data = dict()
    data['title'] = 'Контакти'
    data['page'] = 'contacts'
    data['app'] = 'home'
    return render(request, 'home/contacts.html', context=data)
