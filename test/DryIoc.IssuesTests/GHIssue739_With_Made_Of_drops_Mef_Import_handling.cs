using System.ComponentModel.Composition;
using DryIoc.MefAttributedModel;
using NUnit.Framework;

namespace DryIoc.IssuesTests;

[TestFixture]
public class GHIssue739_With_Made_Of_drops_Mef_Import_handling : ITest
{
    public int Run()
    {
        With_Made_Of_ConstructorWithResolvableArguments_keeps_Mef_Import();
        With_Made_Of_and_overrideRegistrationMade_false_keeps_Mef_Import();
        WithOverride_keeps_Mef_Import();
        return 3;
    }

    public interface IServer
    {
        IPrinter Printer { get; }
    }

    public interface IPrinter { }

    [Export(typeof(IServer))]
    public class Server : IServer
    {
        [Import]
        public IPrinter Printer { get; set; }
    }

    [Export(typeof(IPrinter))]
    public class Printer : IPrinter { }

    [Test]
    public void With_Made_Of_ConstructorWithResolvableArguments_keeps_Mef_Import()
    {
        var rules = Rules.Default.WithMefAttributedModel()
            .With(Made.Of(FactoryMethod.ConstructorWithResolvableArguments));

        using var container = new Container(rules);
        container.RegisterExports(typeof(Server), typeof(Printer));

        var server = container.Resolve<IServer>();
        Assert.IsNotNull(server.Printer, "MEF [Import] should stay injected after With(Made.Of(...))");
        Assert.IsNotNull(rules.PropertiesAndFields, "MEF property selector should be preserved");
    }

    [Test]
    public void With_Made_Of_and_overrideRegistrationMade_false_keeps_Mef_Import()
    {
        var rules = Rules.Default.WithMefAttributedModel()
            .With(Made.Of(FactoryMethod.ConstructorWithResolvableArguments), overrideRegistrationMade: false);

        using var container = new Container(rules);
        container.RegisterExports(typeof(Server), typeof(Printer));

        var server = container.Resolve<IServer>();
        Assert.IsNotNull(server.Printer, "MEF [Import] should stay injected");
    }

    [Test]
    public void WithOverride_keeps_Mef_Import()
    {
        var rules = Rules.Default.WithMefAttributedModel()
            .WithOverride(factoryMethod: FactoryMethod.ConstructorWithResolvableArguments);

        using var container = new Container(rules);
        container.RegisterExports(typeof(Server), typeof(Printer));

        var server = container.Resolve<IServer>();
        Assert.IsNotNull(server.Printer, "MEF [Import] should stay injected");
    }
}
