from django.db import models


class Article(models.Model):
    title = models.CharField(max_length=100, unique=True, null=False)
    about = models.TextField(max_length=300, null=False)    
    content = models.TextField(max_length=1200, null=False)    
    author = models.CharField(max_length=100, null=False)    
    image = models.FileField(null=False, upload_to='upload/')    
    publish = models.DateTimeField(null=False, auto_now=True)
    source = models.URLField(null=False)

    def __str__(self) -> str:
        return str(self.title)