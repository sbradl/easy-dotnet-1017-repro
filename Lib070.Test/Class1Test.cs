using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib070.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(70, Lib070.Class1.Value);
}
