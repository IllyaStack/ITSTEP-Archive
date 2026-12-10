from django.db import models
from django.contrib.auth.models import User
from products.models import Product


class Order(models.Model):
    ''' Модель замовлення '''
    # 1 - Props:
    title = models.CharField(max_length=100, unique=True)
    user = models.ForeignKey(User, on_delete=models.CASCADE)
    date = models.DateTimeField(auto_now_add=True)
    first_name = models.CharField(max_length=100)
    last_name = models.CharField(max_length=100)
    email = models.CharField(max_length=100)
    address = models.CharField(max_length=100)
    city = models.CharField(max_length=100)
    country = models.CharField(max_length=100)
    zip_code = models.CharField(max_length=100)
    phone = models.CharField(max_length=100)
    notes = models.CharField(max_length=100)

    # 2 - Repr:
    def __str__(self) -> str:
        return str(self.title)
    
class OrderItem(models.Model):
    ''' Модель товару у складі певного замовлення '''
    # 1 - Props:
    order = models.ForeignKey(Order, on_delete=models.CASCADE)
    products = models.ForeignKey(Product, on_delete=models.CASCADE)
    quantity = models.IntegerField(default=1)

    # 2 - Repr:
    def __str__(self) -> str:
        return str(self.order.title) + '-' + str(self.product.name)
    