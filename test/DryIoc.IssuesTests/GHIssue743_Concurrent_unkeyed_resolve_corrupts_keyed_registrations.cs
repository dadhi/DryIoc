using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;

namespace DryIoc.IssuesTests
{
    [TestFixture]
    public class GHIssue743_Concurrent_unkeyed_resolve_corrupts_keyed_registrations : ITest
    {
        public int Run()
        {
            Concurrent_unkeyed_and_keyed_resolves_keep_all_registrations();
            return 1;
        }

        [Test]
        public void Concurrent_unkeyed_and_keyed_resolves_keep_all_registrations()
        {
            const int keys = 50;
            var container = new Container(Rules.Default.WithFactorySelector(Rules.SelectLastRegisteredFactory()));

            container.Register<IHandler, Dispatcher>();
            for (var i = 0; i < keys; i++)
                container.Register<IHandler, Handler>(serviceKey: i);

            var errors = new ConcurrentBag<string>();
            Parallel.For(0, 20000, i =>
            {
                try
                {
                    using var scope = container.OpenScope();
                    if (scope.Resolve<IHandler>() is not Dispatcher)
                        errors.Add("wrong unkeyed service");
                    scope.Resolve<IHandler>(serviceKey: i % keys);
                }
                catch (Exception ex)
                {
                    errors.Add(ex.GetType().Name + ": " + ex.Message.Split('\n')[0]);
                }
            });

            var registeredKeys = container.GetServiceRegistrations()
                .Where(r => r.ServiceType == typeof(IHandler) && r.OptionalServiceKey is int)
                .Select(r => (int)r.OptionalServiceKey)
                .ToList();

            Assert.IsEmpty(errors, string.Join(Environment.NewLine, errors.Take(5)));
            Assert.AreEqual(keys, registeredKeys.Distinct().Count(),
                "registry corrupted: {0} distinct keys of {1}", registeredKeys.Distinct().Count(), keys);
        }

        public interface IHandler { }

        public class Dispatcher : IHandler { }

        public class Handler : IHandler { }
    }
}
