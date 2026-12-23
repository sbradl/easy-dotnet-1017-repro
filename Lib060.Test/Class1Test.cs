using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib060.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(60, Lib060.Class1.Value);
}
