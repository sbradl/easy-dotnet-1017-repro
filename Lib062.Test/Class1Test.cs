using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib062.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(62, Lib062.Class1.Value);
}
