using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib004.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(4, Lib004.Class1.Value);
}
