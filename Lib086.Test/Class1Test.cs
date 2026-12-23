using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib086.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(86, Lib086.Class1.Value);
}
