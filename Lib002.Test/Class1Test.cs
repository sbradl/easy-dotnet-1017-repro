using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib002.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(2, Lib002.Class1.Value);
}
