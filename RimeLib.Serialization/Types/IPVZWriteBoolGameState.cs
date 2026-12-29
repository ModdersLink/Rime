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
	/// PVZWriteBoolGameState, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IPVZWriteBoolGameState :
		IPVZWriteGameStateData
	{
		/// <remarks>
		/// GameState: 'AntRef' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable in PVZGW2, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IAntRef GameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Value: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: false in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
