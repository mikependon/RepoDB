#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Linq;

namespace RepoDb.UnitTests.Extensions
{
    [TestClass]
    public class DbConnectionExtensionToQueryGroupTest
    {
        [TestMethod]
        public void TestToQueryGroupReturnsTheSameQueryGroupWhenPassedAsObject()
        {
            // Setup
            var queryGroup = new QueryGroup(new QueryField("Id", 1));

            // Act
            var actual = DbConnectionExtension.ToQueryGroup((object)queryGroup);

            // Assert
            Assert.AreSame(queryGroup, actual);
        }

        [TestMethod]
        public void TestToQueryGroupDoesNotTurnQueryGroupPropertiesIntoFields()
        {
            // Setup
            var queryGroup = new QueryGroup(new QueryField("Id", 1));

            // Act
            var actual = DbConnectionExtension.ToQueryGroup((object)queryGroup);

            // Assert
            var fields = actual.GetFields(true).ToArray();
            Assert.AreEqual(1, fields.Length);
            Assert.AreEqual("Id", fields[0].Field.Name);
        }

        [TestMethod]
        public void TestToQueryGroupWithNull()
        {
            // Act
            var actual = DbConnectionExtension.ToQueryGroup((object)null);

            // Assert
            Assert.IsNull(actual);
        }
    }
}
