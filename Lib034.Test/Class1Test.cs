using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib034.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(34, Lib034.Class1.Value);
}
