using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib036.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(36, Lib036.Class1.Value);
}
