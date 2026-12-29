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
	/// DylanCollectibleData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IDylanCollectibleData :
		IDataContainer
	{
		/// <remarks>
		/// AdditionalData: 'DylanCollectibleInstanceData' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IDylanCollectibleInstanceData? AdditionalData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CodexId: 'JournalUniqueIdWrapper' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IJournalUniqueIdWrapper? CodexId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PropertyId: 'PersistencePropertyId' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { PropertyId: 0 } in Morrison.<br/>
		/// </remarks>
		IPersistencePropertyId PropertyId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowPopup: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool ShowPopup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
