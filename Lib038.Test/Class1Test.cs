using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib038.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(38, Lib038.Class1.Value);
}
