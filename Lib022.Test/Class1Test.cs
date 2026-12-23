using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib022.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(22, Lib022.Class1.Value);
}
