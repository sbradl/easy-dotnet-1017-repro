using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib108.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(108, Lib108.Class1.Value);
}
