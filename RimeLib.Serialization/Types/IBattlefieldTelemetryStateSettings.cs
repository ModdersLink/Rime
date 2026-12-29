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
	/// BattlefieldTelemetryStateSettings, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IBattlefieldTelemetryStateSettings :
		ISystemSettings
	{
		/// <remarks>
		/// CommoRoseActionEnum: 'DesignerEnumeration' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IDesignerEnumeration? CommoRoseActionEnum
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerStateMappings: 'TelemetryPlayerStateMapStruct[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<ITelemetryPlayerStateMapStruct?> PlayerStateMappings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PingTypes: 'EnumTypeInfoAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IEnumTypeInfoAsset? PingTypes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerStateAsset: 'TelemetryPlayerStateMapAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		ITelemetryPlayerStateMapAsset? PlayerStateAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleStateMappings: 'TelemetryVehicleStateMapStruct[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<ITelemetryVehicleStateMapStruct> VehicleStateMappings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
