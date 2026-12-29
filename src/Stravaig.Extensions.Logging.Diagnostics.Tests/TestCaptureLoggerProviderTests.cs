using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;
using NUnit.Framework;
using Shouldly;

namespace Stravaig.Extensions.Logging.Diagnostics.Tests
{
    [TestFixture]
    public class TestCaptureLoggerProviderTests
    {
        [TestCase(true)]
        [TestCase(false)]
        public void GetLogEntriesForMultipleTypesReturnsOnlySelectedLogsInSequence(bool useGenerics)
        {
            using var provider = new TestCaptureLoggerProvider();
            // ReSharper disable once AccessToDisposedClosure - Will be disposed together with provider.
            using var factory = LoggerFactory.Create(builder => builder.AddProvider(provider));
            var first = factory.CreateLogger<Logger1>();
            var second = factory.CreateLogger<Logger2>();

            first.LogInformation("One");
            factory.CreateLogger<Logger3>().LogInformation("Unrelated");
            second.LogInformation("Two");
            first.LogInformation("Three");

            var logs = useGenerics
                ? provider.GetLogEntriesFor<Logger2, Logger1>()
                : provider.GetLogEntriesFor(typeof(Logger2), typeof(Logger1));

            logs.Select(log => log.OriginalMessage).ShouldBe(["One", "Two", "Three"]);
        }

        [Test]
        public void GetLogEntriesForMultipleTypesIncludesEveryTypeArgument()
        {
            using var provider = new TestCaptureLoggerProvider();
            provider.CreateLogger<Logger1>().LogInformation("One");
            provider.CreateLogger<Logger2>().LogInformation("Two");
            provider.CreateLogger<Logger3>().LogInformation("Three");
            provider.CreateLogger<Logger4>().LogInformation("Four");
            provider.CreateLogger<Logger5>().LogInformation("Five");
            provider.CreateLogger<Logger6>().LogInformation("Six");

            var all = provider.GetAllLogEntries();
            provider.GetLogEntriesFor<Logger1, Logger2, Logger3>().ShouldBe(all.Take(3));
            provider.GetLogEntriesFor<Logger1, Logger2, Logger3, Logger4>().ShouldBe(all.Take(4));
            provider.GetLogEntriesFor<Logger1, Logger2, Logger3, Logger4, Logger5>().ShouldBe(all.Take(5));
            provider.GetLogEntriesFor<Logger1, Logger2, Logger3, Logger4, Logger5, Logger6>().ShouldBe(all);
        }

        [Test]
        public void GetLogEntriesForMultipleTypesReadsEachCategoryOnlyOnce()
        {
            using var provider = new TestCaptureLoggerProvider();
            provider.CreateLogger<List<int>>().LogInformation("One");
            provider.CreateLogger<List<string>>().LogInformation("Two");

            var logs = provider.GetLogEntriesFor(typeof(List<int>), typeof(List<int>), typeof(List<string>));

            logs.Select(log => log.OriginalMessage).ShouldBe(["One", "Two"]);
        }

        [Test]
        public void GetLogEntriesForMultipleTypesSkipsEmptyAndMissingCategories()
        {
            using var provider = new TestCaptureLoggerProvider();
            provider.CreateLogger<Logger1>();
            provider.GetLogEntriesFor<Logger1, Logger2>().ShouldBeEmpty();

            provider.CreateLogger<Logger3>().LogInformation("One");

            var logs = provider.GetLogEntriesFor<Logger1, Logger2, Logger3>();
            logs.Single().OriginalMessage.ShouldBe("One");
            provider.GetLogEntriesFor(typeof(Logger3), Array.Empty<Type>()).ShouldBe(logs);
            provider.GetCategories().Count.ShouldBe(2);
        }

        [Test]
        public void GetLogEntriesForMultipleTypesRejectsNullArguments()
        {
            using var provider = new TestCaptureLoggerProvider();

            Should.Throw<ArgumentNullException>(() => provider.GetLogEntriesFor(null!, typeof(Logger1)));
            Should.Throw<ArgumentNullException>(() => provider.GetLogEntriesFor(typeof(Logger1), null!));
            Should.Throw<ArgumentNullException>(() => provider.GetLogEntriesFor(typeof(Logger1), [null]));
        }

        [Test]
        [TestCase(false)]
        [TestCase(true)]
        public void GetAllLogEntriesReturnsLogsInCorrectSequence(bool useTyped)
        {
            var provider = new TestCaptureLoggerProvider();

            ITestCaptureLogger logger1 = useTyped
                ? provider.CreateLogger<Logger1>()
                : provider.CreateLogger("logger1");
            ITestCaptureLogger logger2 = useTyped
                ? provider.CreateLogger<Logger2>()
                : provider.CreateLogger("logger2");

            logger1.LogInformation("One");
            logger2.LogInformation("Two");
            logger1.LogInformation("Three");
            logger1.LogInformation("Four");
            logger2.LogInformation("Five");

            var allLogs = provider.GetAllLogEntries();
            allLogs[0].OriginalMessage.ShouldBe("One");
            allLogs[1].OriginalMessage.ShouldBe("Two");
            allLogs[2].OriginalMessage.ShouldBe("Three");
            allLogs[3].OriginalMessage.ShouldBe("Four");
            allLogs[4].OriginalMessage.ShouldBe("Five");
        }

        [Test]
        [TestCase(false)]
        [TestCase(true)]
        public void GetAllLogEntriesWithExceptionsReturnsLogsInCorrectSequence(bool useTyped)
        {
            var provider = new TestCaptureLoggerProvider();

            ITestCaptureLogger logger1 = useTyped
                ? provider.CreateLogger<Logger1>()
                : provider.CreateLogger("logger1");
            ITestCaptureLogger logger2 = useTyped
                ? provider.CreateLogger<Logger2>()
                : provider.CreateLogger("logger2");

            logger1.LogInformation(new Exception(), "One");
            logger2.LogInformation("Two");
            logger1.LogInformation("Three");
            logger1.LogInformation(new Exception(), "Four");
            logger2.LogInformation(new Exception(), "Five");

            var allLogsWithExceptions = provider.GetAllLogEntriesWithExceptions();
            allLogsWithExceptions[0].OriginalMessage.ShouldBe("One");
            allLogsWithExceptions[1].OriginalMessage.ShouldBe("Four");
            allLogsWithExceptions[2].OriginalMessage.ShouldBe("Five");
        }

        [Test]
        public void GetCategoriesReturnsListOfCategoryNames()
        {
            var provider = new TestCaptureLoggerProvider();
            var factory = new LoggerFactory();
            factory.AddProvider(provider);

            provider.CreateLogger("logger1");
            provider.CreateLogger("logger2");
            factory.CreateLogger<TestCaptureLoggerTests>();

            var categories = provider.GetCategories();
            categories.Count.ShouldBe(3);
            categories.ShouldContain("logger1");
            categories.ShouldContain("logger2");
            categories.ShouldContain(typeof(TestCaptureLoggerTests).FullName);
        }

        [Test]
        [TestCase(false)]
        [TestCase(true)]
        public void ResetAfterLoggingReturnsZeroLogs(bool useTyped)
        {
            var provider = new TestCaptureLoggerProvider();

            ITestCaptureLogger logger1 = useTyped
                ? provider.CreateLogger<Logger1>()
                : provider.CreateLogger("logger1");
            ITestCaptureLogger logger2 = useTyped
                ? provider.CreateLogger<Logger2>()
                : provider.CreateLogger("logger2");

            logger1.LogInformation("One");
            logger2.LogInformation("Two");
            logger1.LogInformation("Three");
            logger1.LogInformation("Four");
            logger2.LogInformation("Five");

            provider.Reset();

            provider.GetAllLogEntries().ShouldBeEmpty();
        }

        [Test]
        [TestCase(false)]
        [TestCase(true)]
        public void ReuseAfterResetReturnsOnlyNewLogs(bool useTyped)
        {
            var provider = new TestCaptureLoggerProvider();

            ITestCaptureLogger logger1 = useTyped
                ? provider.CreateLogger<Logger1>()
                : provider.CreateLogger("Logger1");
            ITestCaptureLogger logger2 = useTyped
                ? provider.CreateLogger<Logger2>()
                : provider.CreateLogger("Logger2");

            logger1.LogInformation("Old-One");
            logger2.LogInformation("Old-Two");

            provider.Reset();

            ITestCaptureLogger loggerNew1 = useTyped
                ? provider.CreateLogger<Logger1>()
                : provider.CreateLogger("Logger1");
            ITestCaptureLogger loggerNew2 = useTyped
                ? provider.CreateLogger<Logger2>()
                : provider.CreateLogger("Logger2");
            ITestCaptureLogger logger3 = useTyped
                ? provider.CreateLogger<Logger3>()
                : provider.CreateLogger("Logger3");

            loggerNew1.LogInformation("One");
            loggerNew2.LogInformation("Two");
            logger3.LogInformation("Three");

            var allLogs = provider.GetAllLogEntries();
            allLogs[0].OriginalMessage.ShouldBe("One");
            allLogs[0].CategoryName.ShouldContain("Logger1");
            allLogs[1].OriginalMessage.ShouldBe("Two");
            allLogs[1].CategoryName.ShouldContain("Logger2");
            allLogs[2].OriginalMessage.ShouldBe("Three");
            allLogs[2].CategoryName.ShouldContain("Logger3");

            logger1.ShouldBeSameAs(loggerNew1);
            logger2.ShouldBeSameAs(loggerNew2);
        }

        // Classes exist for to attach a logger.
        // ReSharper disable ClassNeverInstantiated.Local
        private class Logger1;

        private class Logger2;

        private class Logger3;

        private class Logger4;

        private class Logger5;

        private class Logger6;
        // ReSharper restore ClassNeverInstantiated.Local
    }
}
