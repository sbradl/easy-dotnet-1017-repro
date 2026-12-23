using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib112.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(112, Lib112.Class1.Value);
}
