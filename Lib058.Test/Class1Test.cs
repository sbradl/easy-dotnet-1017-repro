using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib058.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(58, Lib058.Class1.Value);
}
