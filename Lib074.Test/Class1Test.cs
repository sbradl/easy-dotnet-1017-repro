using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib074.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(74, Lib074.Class1.Value);
}
