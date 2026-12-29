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
	/// BlazeInventoryAsset, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana.<br/>
	/// </remarks>
	public interface IBlazeInventoryAsset :
		IInventoryAsset
	{
		/// <remarks>
		/// TalliedConsumables: 'TalliedConsumableGroup' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		ITalliedConsumableGroup? TalliedConsumables
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TemporalConsumables: 'TemporalConsumableGroup' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		ITemporalConsumableGroup? TemporalConsumables
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
