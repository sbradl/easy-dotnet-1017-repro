using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib094.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(94, Lib094.Class1.Value);
}
