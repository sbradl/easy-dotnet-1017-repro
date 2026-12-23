using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib012.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(12, Lib012.Class1.Value);
}
