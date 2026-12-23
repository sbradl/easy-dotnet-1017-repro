using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib050.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(50, Lib050.Class1.Value);
}
