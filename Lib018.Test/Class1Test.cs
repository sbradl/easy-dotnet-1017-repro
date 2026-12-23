using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib018.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(18, Lib018.Class1.Value);
}
