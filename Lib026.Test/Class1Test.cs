using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib026.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(26, Lib026.Class1.Value);
}
