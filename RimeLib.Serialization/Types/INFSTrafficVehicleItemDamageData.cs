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
	/// NFSTrafficVehicleItemDamageData, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface INFSTrafficVehicleItemDamageData :
		IBaseNFSTrafficVehicleItemDamageData
	{
		/// <remarks>
		/// StrengthToughnessData: 'RaceVehicleDamageModelStrengthToughnessData' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IRaceVehicleDamageModelStrengthToughnessData? StrengthToughnessData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StrengthToughnessMaterialPair: 'MaterialDecl' in Excalibur.<br/>
		/// Flags: Blittable in Excalibur.<br/>
		/// Default: { Packed: 0 } in Excalibur.<br/>
		/// </remarks>
		IMaterialDecl StrengthToughnessMaterialPair
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
