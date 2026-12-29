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
	/// TalliedConsumableGroup, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana.<br/>
	/// </remarks>
	public interface ITalliedConsumableGroup :
		IConsumableGroupAsset
	{
		/// <remarks>
		/// TalliedConsumables: 'TalliedConsumableData[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<ITalliedConsumableData?> TalliedConsumables
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
