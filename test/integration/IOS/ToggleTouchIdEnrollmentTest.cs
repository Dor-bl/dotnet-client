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

using System.Collections.Generic;
using NUnit.Framework;
using OpenQA.Selenium.Appium.Interfaces;
using OpenQA.Selenium.Appium.iOS;
using OpenQA.Selenium.Remote;

namespace Appium.Net.Integration.Tests.IOS
{
    public class ToggleTouchIdEnrollmentTest
    {
        private sealed class FakeExecuteMethod : IExecuteMethod
        {
            public string CommandName { get; private set; }
            public Dictionary<string, object> Parameters { get; private set; }

            public Response Execute(string commandName, Dictionary<string, object> parameters)
            {
                CommandName = commandName;
                Parameters = parameters;
                return null;
            }
        }

        [TestCase(true)]
        [TestCase(false)]
        public void SendsEnrollBiometricScriptWithIsEnabled(bool enabled)
        {
            var executeMethod = new FakeExecuteMethod();

            IOSCommandExecutionHelper.ToggleTouchIdEnrollment(executeMethod, enabled);

            Assert.That(executeMethod.CommandName, Is.EqualTo(DriverCommand.ExecuteScript));
            Assert.That(executeMethod.Parameters["script"], Is.EqualTo("mobile:enrollBiometric"));

            var args = (object[])executeMethod.Parameters["args"];
            Assert.That(args, Has.Length.EqualTo(1));

            var scriptArgs = (Dictionary<string, object>)args[0];
            Assert.That(scriptArgs, Has.Count.EqualTo(1));
            Assert.That(scriptArgs["isEnabled"], Is.EqualTo(enabled));
        }
    }
}
