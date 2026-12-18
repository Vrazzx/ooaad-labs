using System.Reflection;
using GameServer.DependencyInjection;
using GameServer.Interfaces;
using GameServer.Models;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using BuiltInMove = GameServer.Commands.MoveCommand;
using OtherMove = GameServer.Tests.Adapters.Extensions.MoveCommand;

namespace GameServer.Tests.Adapters
{
    public sealed class CommandDiscoveryTests
    {
        [Theory]
        [InlineData(true, true)]
        [InlineData(false, true)]
        [InlineData(true, false)]
        [InlineData(false, false)]
        public void AdditionalMovePreservesNavigationAndBothFullKeys(bool builtInFirst, bool together)
        {
            var game = typeof(BuiltInMove).Assembly;
            var extension = typeof(OtherMove).Assembly;
            var first = builtInFirst ? game : extension;
            var second = builtInFirst ? extension : game;
            var registrations = new ServiceCollection();
            var batches = together ? new[] { new[] { first, second, first } } : [[first], [second]];
            foreach (var batch in batches)
            {
                registrations.AddGeneratedGameCommands(batch);
            }

            using var provider = registrations.BuildServiceProvider(validateScopes: true);
            using var scope = provider.CreateScope();
            var properties = new Dictionary<string, object>
            {
                ["Location"] = new Vector(1, 2),
                ["Velocity"] = new Vector(3, 4)
            };

            Resolve("Commands.Move").Execute();

            Assert.Equal(new Vector(4, 6), properties["Location"]);
            Assert.IsType<BuiltInMove>(Resolve("Commands.GameServer_Commands_MoveCommand"));
            Assert.IsType<OtherMove>(Resolve("Commands.GameServer_Tests_Adapters_Extensions_MoveCommand"));

            ICommand Resolve(string key) =>
                scope.ServiceProvider.GetRequiredKeyedService<GameCommandFactory>(key)(properties);
        }

        [Fact]
        public void AmbiguousConstructorReportsBothRolesBeforeRegisteringCommands()
        {
            var services = new ServiceCollection();
            var assembly = new TestAssembly(typeof(BuiltInMove), typeof(AmbiguousCommand));

            var error = Assert.Throws<InvalidOperationException>(() => services.AddGeneratedGameCommands(assembly));

            Assert.Contains(typeof(AmbiguousCommand).FullName!, error.Message);
            Assert.Contains(typeof(IMovingObject).FullName!, error.Message);
            Assert.Contains(typeof(IRotatingObject).FullName!, error.Message);
            Assert.Empty(services);
        }

        [Fact]
        public void RepeatedScansKeepOneFullKeyAndRemoveAmbiguousExtensionAliases()
        {
            var first = new TestAssembly(typeof(First.ExtraCommand));
            var second = new TestAssembly(typeof(Second.ExtraCommand));
            var services = new ServiceCollection().AddGeneratedGameCommands(first);
            Assert.Single(services, descriptor => Equals(descriptor.ServiceKey, "Commands.Extra"));

            services.AddGeneratedGameCommands(first, second);

            Assert.DoesNotContain(services, descriptor => Equals(descriptor.ServiceKey, "Commands.Extra"));
            Assert.Single(services, descriptor => Equals(descriptor.ServiceKey, "Commands.First_ExtraCommand"));
            Assert.Single(services, descriptor => Equals(descriptor.ServiceKey, "Commands.Second_ExtraCommand"));
        }

        [Fact]
        public void ExtensionAloneCannotTakeOverBuiltInMove()
        {
            var services = new ServiceCollection().AddGeneratedGameCommands(typeof(OtherMove).Assembly);

            Assert.DoesNotContain(services, descriptor => Equals(descriptor.ServiceKey, "Commands.Move"));
        }

        private sealed class TestAssembly(params Type[] types) : Assembly
        {
            public override Type[] GetExportedTypes() => types;
        }

        private sealed class AmbiguousCommand : ICommand
        {
            public AmbiguousCommand(IMovingObject target) { }
            public AmbiguousCommand(IRotatingObject target) { }
            public void Execute() { }
        }
    }
}

namespace GameServer.Tests.Adapters.Extensions
{
    public sealed class MoveCommand(IMovingObject target) : ICommand
    {
        public void Execute() => target.Location = target.Velocity;
    }
}

namespace First
{
    internal sealed class ExtraCommand : ICommand
    {
        public ExtraCommand(IMovingObject target) { }
        public void Execute() { }
    }
}

namespace Second
{
    internal sealed class ExtraCommand : ICommand
    {
        public ExtraCommand(IMovingObject target) { }
        public void Execute() { }
    }
}
