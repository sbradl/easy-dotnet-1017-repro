using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib048.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(48, Lib048.Class1.Value);
}
