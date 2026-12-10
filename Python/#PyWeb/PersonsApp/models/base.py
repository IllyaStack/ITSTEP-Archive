from abc import ABC, abstractmethod


class Person(ABC):

    def __init__(self, name:str):
        super().__init__()
        self._name = name
        self._type = ''

    @abstractmethod
    def work(self) -> None:
        pass

    def __str__(self):
        return f'{self._name} - {self._type}'
