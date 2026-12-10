from django.db import models


class Category(models.Model):
    name = models.CharField(max_length=100, unique=True)

    def __str__(self) -> str:
        return str(self.name)


class News(models.Model):
    name = models.CharField(max_length=100, unique=True)
    about = models.TextField(max_length=300)    
    category = models.ForeignKey(Category, on_delete=models.CASCADE)
    photo = models.FileField(upload_to='news/')

    def __str__(self) -> str:
        return str(self.name)
