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
	/// RaceVehicleHealthComponentData, declared in Excalibur, Genesis, Jupiter, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Jupiter, Roboto.<br/>
	/// </remarks>
	public interface IRaceVehicleHealthComponentData :
		IControllableHealthComponentData
	{
		/// <remarks>
		/// HealthProfileSelection: 'RaceVehicleHealthProfileSelectionConfigData' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IRaceVehicleHealthProfileSelectionConfigData? HealthProfileSelection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageScaleOverride: 'Float32' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: 1.0 in Excalibur, Roboto.<br/>
		/// </remarks>
		float DamageScaleOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxHealth: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 500.0 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float MaxHealth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerHealthProfile: 'RaceVehicleHealthProfileConfigData' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: none in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IRaceVehicleHealthProfileConfigData? PlayerHealthProfile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameModeHealthProfiles: 'RaceVehicleHealthProfileList' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IRaceVehicleHealthProfileList? GameModeHealthProfiles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrashedDebugReason: 'CString' in Genesis, Jupiter.<br/>
		/// Flags: LayoutImmutable in Genesis, Jupiter.<br/>
		/// Default: "" in Genesis, Jupiter.<br/>
		/// </remarks>
		string CrashedDebugReason
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
