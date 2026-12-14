using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UniversityAccessSystem.Tests
{
    internal static class TestHelper
    {
        public static void AssertThrows<T>(Action action) where T : Exception
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                if (ex is T) return;
                Assert.Fail($"Очікувався {typeof(T).Name}, але отримано {ex.GetType().Name}.");
            }
            Assert.Fail($"Очікувався {typeof(T).Name}, але виняток не було згенеровано.");
        }
    }
}