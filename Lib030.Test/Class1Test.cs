using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib030.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(30, Lib030.Class1.Value);
}
