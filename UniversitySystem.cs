using System;
using System.Collections.Generic;
using System.Text;

namespace UniversityAccessSystem
{
    public class UniversitySystem : IAccessAuthorized, ILoggable
    {
        public string UniversityName
        {
            get => throw new NotImplementedException();
            set => throw new NotImplementedException();
        }

        public List<Turnstile> Turnstiles
        {
            get => throw new NotImplementedException();
            set => throw new NotImplementedException();
        }

        public List<Person> RegisteredPersons
        {
            get => throw new NotImplementedException();
            set => throw new NotImplementedException();
        }

        public UniversitySystem(string universityName)
        {
            throw new NotImplementedException();
        }

        public bool Authorize(string cardNumber)
        {
            throw new NotImplementedException();
        }

        public void LogEvent(string message)
        {
            throw new NotImplementedException();
        }
    }
}