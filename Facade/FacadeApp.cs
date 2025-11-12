using System;
namespace DesignPatterns.Facade
{
    class RoomBookingSystem
    {
        public void BookRoom(string guest)
        { Console.WriteLine($"Номер забронирован для гостя: {guest}");
        }
        public void CancelRoom(string guest)
        { Console.WriteLine($"Бронирование номера отменено для: {guest}");
        }
    }
    class RestaurantSystem
    {
        public void BookTable(string guest)
        {
            Console.WriteLine($"Стол забронирован для гостя: {guest}");
        }
        public void OrderFood(string guest)
        {
            Console.WriteLine($"{guest} сделал заказ еды в ресторане.");
        }
    }
    class EventManagementSystem
    {
        public void BookHall(string eventName)
        { Console.WriteLine($"Конференц-зал забронирован для мероприятия: {eventName}");
        }
        public void OrderEquipment(string eventName)
        { Console.WriteLine($"Оборудование заказано для мероприятия: {eventName}");
        }
    }
    class CleaningService
    {
        public void ScheduleCleaning(string room)
        { Console.WriteLine($"Уборка запланирована для комнаты: {room}");
        }
        public void PerformCleaning(string room)
        { Console.WriteLine($"Уборка выполнена для комнаты: {room}");
        }
    }
    class TaxiService
    { public void OrderTaxi(string guest)
        { Console.WriteLine($"Такси вызвано для гостя: {guest}");
        }
    }
    class HotelFacade
    {
        private readonly RoomBookingSystem roomBooking = new();
        private readonly RestaurantSystem restaurant = new();
        private readonly EventManagementSystem eventManagement = new();
        private readonly CleaningService cleaning = new();
        private readonly TaxiService taxi = new();
        public void BookRoomWithServices(string guest)
        { Console.WriteLine("\n--- Бронирование номера с дополнительными услугами ---");
            roomBooking.BookRoom(guest);
            restaurant.OrderFood(guest);
            cleaning.ScheduleCleaning("Комната гостя " + guest);
        }
        public void OrganizeEvent(string eventName)
        {
            Console.WriteLine("\n Организация мероприятия");
            eventManagement.BookHall(eventName);
            eventManagement.OrderEquipment(eventName);
            roomBooking.BookRoom("Участники " + eventName);
        }
        public void BookTableWithTaxi(string guest)
        { Console.WriteLine("\nБронирование стола и вызов такси");
            restaurant.BookTable(guest);
            taxi.OrderTaxi(guest);
        }
        public void CancelBooking(string guest)
        { Console.WriteLine("\nОтмена бронирования");
            roomBooking.CancelRoom(guest);
        }
        public void RequestCleaning(string room)
        { Console.WriteLine("\nУборка по запросу");
            cleaning.PerformCleaning(room);
        }
    }
    class FacadeApp
    {
        public static void Run()
        { Console.WriteLine(" Демонстрация паттерн Фасад");
            HotelFacade hotel = new HotelFacade();
            hotel.BookRoomWithServices("Алекс");
            hotel.OrganizeEvent("IT Конференция");
            hotel.BookTableWithTaxi("Дарын");
            hotel.RequestCleaning("Комната 444");
            hotel.CancelBooking("Пацан");
            Console.WriteLine("\nРабота завершена.");
        }
    }
}