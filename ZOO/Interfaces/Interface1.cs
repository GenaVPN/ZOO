using System;

namespace ZOO.Interfaces
{
    // Всё, что можно продать: животное или товар.
    // Через этот интерфейс продажа работает с разными объектами одинаково.
    public interface ISellable
    {
        // Название (имя животного или название товара)
        string Name { get; }

        // Цена продажи
        decimal Price { get; set; }

        // Краткое описание. У каждого типа реализовано по-своему (полиморфизм)
        string GetDescription();
    }
}
