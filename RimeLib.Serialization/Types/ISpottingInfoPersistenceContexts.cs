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
	/// SpottingInfoPersistenceContexts, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Glacier.<br/>
	/// </remarks>
	public interface ISpottingInfoPersistenceContexts
	{
		/// <remarks>
		/// Spot_ItemGuid: 'Guid' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Glacier.<br/>
		/// </remarks>
		Guid Spot_ItemGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Spot_SpotterContext: 'PersistenceContextObject' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { ContextType: 0, ContextId: -1 } in Glacier.<br/>
		/// </remarks>
		IPersistenceContextObject? Spot_SpotterContext
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Spot_BlockerContext: 'PersistenceContextObject' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { ContextType: 0, ContextId: -1 } in Glacier.<br/>
		/// </remarks>
		IPersistenceContextObject? Spot_BlockerContext
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Spot_SpottedContext: 'PersistenceContextObject' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { ContextType: 0, ContextId: -1 } in Glacier.<br/>
		/// </remarks>
		IPersistenceContextObject? Spot_SpottedContext
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpottingTypeHash: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		uint SpottingTypeHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpotDuration: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float SpotDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpottingBlocked: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool SpottingBlocked
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
