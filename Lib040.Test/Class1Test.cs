using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib040.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(40, Lib040.Class1.Value);
}
