using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib106.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(106, Lib106.Class1.Value);
}
