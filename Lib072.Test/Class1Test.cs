using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib072.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(72, Lib072.Class1.Value);
}
