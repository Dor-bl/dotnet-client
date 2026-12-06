//Licensed under the Apache License, Version 2.0 (the "License");
//you may not use this file except in compliance with the License.
//See the NOTICE file distributed with this work for additional
//information regarding copyright ownership.
//You may obtain a copy of the License at
//
//   http://www.apache.org/licenses/LICENSE-2.0
//
//Unless required by applicable law or agreed to in writing, software
//distributed under the License is distributed on an "AS IS" BASIS,
//WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
//See the License for the specific language governing permissions and
//limitations under the License.

using System;
using NUnit.Framework;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using OpenQA.Selenium.Appium.Windows;

namespace Appium.Net.Integration.Tests.Windows
{
    public class WindowsDriverTests
    {
        private WindowsDriver _driver;

        [SetUp]
        public void SetUp()
        {
            // The members under test throw before touching any driver state, so no session
            // (and no constructor call) is needed to exercise them.
#if NETFRAMEWORK
            _driver = (WindowsDriver)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(WindowsDriver));
#else
            _driver = (WindowsDriver)System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(WindowsDriver));
#endif
        }

        [Test]
        public void PressKeyCodeWithKeyEventThrowsNotSupportedException()
        {
            var keyEvent = new KeyEvent();
            Assert.Throws<NotSupportedException>(() => _driver.PressKeyCode(keyEvent));
        }

        [Test]
        public void LongPressKeyCodeWithKeyEventThrowsNotSupportedException()
        {
            var keyEvent = new KeyEvent();
            Assert.Throws<NotSupportedException>(() => _driver.LongPressKeyCode(keyEvent));
        }

        [Test]
        public void SetContextThrowsNotSupportedException()
        {
            Assert.Throws<NotSupportedException>(() => _driver.Context = "NATIVE_APP");
        }
    }
}
