from django.shortcuts import render, redirect
from .models import Category, News
from django.core.paginator import Paginator, EmptyPage, PageNotAnInteger


def index_view(request):
    # -> 1
    categories = Category.objects.all()
    news = News.objects.all()

    # -> 2
    selected_category_id = request.GET.get('category')
    selected_news_id = request.GET.get('news')

    # -> 3
    if selected_news_id:
        news = news.filter(news_id=selected_news_id)
        
    # -> 4
    if selected_category_id:
        category = category.filter(category_id=selected_category_id)
        
    # -> 5
    page_size = 2
    paginator = Paginator(news, page_size)
    page_number = request.GET.get('page')

    # -> 6
    try: 
        paginated_news = paginator.get_page(page_number)
    except PageNotAnInteger:
        paginated_news = paginator.page(1)
    except EmptyPage:
        paginated_news = paginator.page(paginator.num_pages)

    # -> 7
    return render(request, 'news/index.html', context={
            'title': 'Новини',
            'page': 'index',
            'app': 'news',
            'categories': categories,
            'news': paginated_news,
            'selected_category_id': selected_category_id,
            'selected_news_id': selected_news_id,
        })


def details_view(request, news_id):
    news_item = News.objects.filter(pk=news_id).first()
    return render(request, 'news/details.html', context={
        'title': 'Деталі',
        'page': 'details',
        'app': 'news',
        'news_item': news_item
    })