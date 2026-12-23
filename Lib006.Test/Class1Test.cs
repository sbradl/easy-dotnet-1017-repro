using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib006.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(6, Lib006.Class1.Value);
}
