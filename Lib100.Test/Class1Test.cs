using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib100.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(100, Lib100.Class1.Value);
}
