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
	/// AimingConstraintEntityBinding, declared in Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IAimingConstraintEntityBinding
	{
		/// <remarks>
		/// ProneAimLimit: 'AntRef' in Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable in Havana, PVZGW1, Tunguska, Warsaw, none in MOHW, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Havana, PVZGW1, Tunguska, Warsaw, { AssetId: -1 } in Venice.<br/>
		/// </remarks>
		IAntRef ProneAimLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProneAimDistance: 'AntRef' in Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable in Havana, PVZGW1, Tunguska, Warsaw, none in MOHW, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Havana, PVZGW1, Tunguska, Warsaw, { AssetId: -1 } in Venice.<br/>
		/// </remarks>
		IAntRef ProneAimDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
