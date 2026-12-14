using System;
using System.Collections.Generic;
using System.Text;

namespace UniversityAccessSystem
{
   // Контракт для об'єктів, які вміють перевіряти право доступу за карткою.
   public interface IAccessAuthorized
    {
        //Загальна перевірка: чи зареєстрована картка та чи активна вона.
        bool Authorize(string cardNumber);

        // Перевірка доступу до конкретної точки доступу (турнікет, двері).
        bool AuthorizeAt(int accessPointId, string cardNumber);
    }
}