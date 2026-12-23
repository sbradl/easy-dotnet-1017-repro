using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib024.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(24, Lib024.Class1.Value);
}
