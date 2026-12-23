using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib110.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(110, Lib110.Class1.Value);
}
