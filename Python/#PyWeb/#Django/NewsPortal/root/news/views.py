from django.shortcuts import render
from .models import Article
from django.core.paginator import Paginator


def index(request):
    data = dict()

    data['title'] = 'Новини'
    all_articles = Article.objects.all()
    data['all_articles'] = all_articles

    SIZE = 2
    paginator = Paginator(all_articles, SIZE)
    page_number = request.GET.get('page')

    page_obj = paginator.get_page(page_number)
    data['page_obj'] = page_obj

    return render(request, 'news/index.html', context=data)


def create(request):
    data = dict()
    data['title'] = 'Створення новини'
    return render(request, 'news/create.html', context=data)


def delete(request):
    data = dict()   
    data['title'] = 'Видалення новини'
    return render(request, 'news/delete.html', context=data)


def details(request):
    data = dict()
    data['title'] = 'Деталі новини'
    return render(request, 'news/details.html', context=data)


def update(request):
    data = dict()   
    data['title'] = 'Редагування новини'
    return render(request, 'news/update.html', context=data)
