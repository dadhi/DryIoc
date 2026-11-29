using System.Reflection.Emit;
using DryIoc.FastExpressionCompiler.LightExpression;
using NUnit.Framework;

namespace DryIoc.UnitTests
{
    [TestFixture]
    public class ILGeneratorHacksTests
    {
        [Test]
        public void GetNextLocalVarIndex_adds_the_local_signature_and_advances_the_index()
        {
            var method = new DynamicMethod("test", typeof(void), System.Type.EmptyTypes);
            var il = method.GetILGenerator();

            Assert.That(il.GetNextLocalVarIndex(typeof(int)), Is.EqualTo(0));
            Assert.That(il.DeclareLocal(typeof(string)).LocalIndex, Is.EqualTo(1));
        }
    }
}
