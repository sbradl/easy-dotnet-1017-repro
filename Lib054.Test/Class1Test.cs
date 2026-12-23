using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib054.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(54, Lib054.Class1.Value);
}
