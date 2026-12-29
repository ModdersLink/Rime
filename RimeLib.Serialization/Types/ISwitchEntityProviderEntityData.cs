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
	/// SwitchEntityProviderEntityData, declared in Glacier, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Morrison.<br/>
	/// </remarks>
	public interface ISwitchEntityProviderEntityData :
		IProviderEntityData
	{
		/// <remarks>
		/// EntityProviders: 'EntityProvider[]' in Glacier, Morrison.<br/>
		/// Flags: none in Glacier, Morrison.<br/>
		/// </remarks>
		IList<IEntityProvider?> EntityProviders
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Value: 'Int32' in Glacier, Morrison.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Glacier, Morrison.<br/>
		/// </remarks>
		int Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
