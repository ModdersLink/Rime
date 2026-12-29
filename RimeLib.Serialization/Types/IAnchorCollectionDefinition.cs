///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// AnchorCollectionDefinition, declared in Beyond, Glacier, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Glacier, Morrison.<br/>
	/// </remarks>
	public interface IAnchorCollectionDefinition
	{
		/// <summary>
		/// The type of AnchorCollectionDefinition.VolumeLinks, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IGuidList&gt;: 'GuidList[]' from Beyond, Morrison.<br/>
		/// IList&lt;I_type_0xca664ece&gt;: '_type_0xca664ece[]' from Glacier.<br/>
		/// </remarks>
		public union VolumeLinksUnion(IList<IGuidList>, IList<I_type_0xca664ece>);

		/// <remarks>
		/// VolumeLinks: 'GuidList[]' in Beyond, Morrison, '_type_0xca664ece[]' in Glacier.<br/>
		/// Flags: none in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		VolumeLinksUnion VolumeLinks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HashedId: 'UInt64' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: 0 in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		ulong HashedId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParentId: 'UInt64' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: 0 in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		ulong ParentId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChildIds: 'UInt64[]' in Beyond, Glacier, Morrison.<br/>
		/// Flags: none in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		IList<ulong> ChildIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
