from django.db import models
from django.contrib.auth.models import User
from products.models import Product

class CartItem(models.Model):
    ''' Модель товару в кошику користувача '''

    user = models.ForeignKey(User, on_delete=models.CASCADE)
    product = models.ForeignKey(Product, on_delete=models.CASCADE)
    quantity = models.FloatField(default=1.0)
    data = models.DateTimeField(auto_now_add=True)
    notes = models.TextField(max_length=500)

    def __str__(self) -> str:
        return str(self.product) + '/' + str(self.user.username)
