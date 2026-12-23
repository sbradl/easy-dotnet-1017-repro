using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib082.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(82, Lib082.Class1.Value);
}
