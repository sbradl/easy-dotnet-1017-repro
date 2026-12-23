using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib088.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(88, Lib088.Class1.Value);
}
