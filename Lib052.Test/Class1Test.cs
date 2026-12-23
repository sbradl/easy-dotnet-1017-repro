using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib052.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(52, Lib052.Class1.Value);
}
