using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib032.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(32, Lib032.Class1.Value);
}
