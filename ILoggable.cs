using System;
using System.Collections.Generic;
using System.Text;

namespace UniversityAccessSystem
{
    public interface ILoggable
    {
        void LogEvent(string message);
    }
}