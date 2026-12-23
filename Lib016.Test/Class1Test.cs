using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib016.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(16, Lib016.Class1.Value);
}
