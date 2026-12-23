using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib104.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(104, Lib104.Class1.Value);
}
