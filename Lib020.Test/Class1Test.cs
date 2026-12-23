using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib020.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(20, Lib020.Class1.Value);
}
