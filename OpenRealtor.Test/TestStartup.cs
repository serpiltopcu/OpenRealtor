using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Test
{
    public class TestStartup : IDisposable
    {
        public TestStartup() => Testing.Init();
        public void Dispose() { }
    }

    [CollectionDefinition("UserTest")]
    public class UserTestCollection : ICollectionFixture<TestStartup> { }

    [CollectionDefinition("OfferTest")]
    public class OfferTestCollection : ICollectionFixture<TestStartup> { }
    [CollectionDefinition("ContactUsTest")]
    public class ContactUsTestCollection : ICollectionFixture<TestStartup> { }

    [CollectionDefinition("DocumentTest")]
    public class DocumentTestCollection : ICollectionFixture<TestStartup> { }
    [CollectionDefinition("HomePreferenceTest")]
    public class HomePreferenceTestCollection : ICollectionFixture<TestStartup> { }

    [CollectionDefinition("TaskTimelineTest")]
    public class TaskTimelineTestCollection : ICollectionFixture<TestStartup> { }
}
