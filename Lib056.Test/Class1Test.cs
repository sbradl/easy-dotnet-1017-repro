using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib056.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(56, Lib056.Class1.Value);
}
