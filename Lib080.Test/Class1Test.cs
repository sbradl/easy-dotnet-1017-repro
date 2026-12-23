using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib080.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(80, Lib080.Class1.Value);
}
