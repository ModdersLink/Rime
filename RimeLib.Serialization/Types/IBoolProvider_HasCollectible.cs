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
	/// BoolProvider_HasCollectible, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IBoolProvider_HasCollectible :
		IBoolProvider
	{
		/// <remarks>
		/// Collectible: 'DylanCollectibleType' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IDylanCollectibleType? Collectible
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
	}
}
