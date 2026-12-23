using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib064.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(64, Lib064.Class1.Value);
}
