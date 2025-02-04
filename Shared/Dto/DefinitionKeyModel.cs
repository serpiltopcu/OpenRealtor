using Shared.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dto
{
    public static class DefinitionKeyModel
    {
        public static readonly Guid UserRoleKey = Guid.Parse("5ff7dba7-7a23-400c-ac28-4291dbdf4cbb");
        public static readonly Guid UserStatusKey = Guid.Parse("2e7597ab-7cfc-4492-b8b2-30256e239ac7");
        public static readonly Guid PropertyStatusKey = Guid.Parse("ea8c3d59-2397-4866-b16b-20e3f2136b7a");
        public static readonly Guid PropertyListingStatusKey = Guid.Parse("fece1639-b07c-46df-a5ba-714322fc4905");
        public static readonly Guid PropertyListingTypeKey = Guid.Parse("2ce179b8-2602-46ea-9ea7-bb9c0dcaa821");
        public static readonly Guid PropertyTypeKey = Guid.Parse("1345d5d3-d357-4e8c-ab9e-d0109df13d8f");
        public static readonly Guid FeatureParameterKey = Guid.Parse("2ac12014-e27c-4c17-abab-bfa0c6667026");
    }
}
