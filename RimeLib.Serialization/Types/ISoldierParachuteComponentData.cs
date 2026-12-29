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
	/// SoldierParachuteComponentData, declared in Casablanca, Glacier, Havana, Kingston, MOHW, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Havana, Kingston, MOHW, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface ISoldierParachuteComponentData :
		IGameComponentData,
		IDiceMeshComponentData,
		IComponentData
	{
		/// <remarks>
		/// Realm: 'Realm' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 2 in Casablanca, Tunguska.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Binding: 'SoldierParachuteBinding' in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable in Casablanca, none in Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Default: { Enabled: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SteerLeftRight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AccelerateBrake: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Pitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Roll: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RelativeForwardAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DisableTimer: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca, { Enabled: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SteerLeftRight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AccelerateBrake: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Pitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Roll: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Havana, Tunguska, Warsaw, { Enabled: { AssetId: -1 }, SteerLeftRight: { AssetId: -1 }, AccelerateBrake: { AssetId: -1 }, Pitch: { AssetId: -1 }, Roll: { AssetId: -1 } } in Venice.<br/>
		/// </remarks>
		ISoldierParachuteBinding Binding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimingConstraints: 'AimingConstraintsData' in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Havana, Tunguska, Warsaw, none in MOHW, Venice.<br/>
		/// Default: { MinYaw: -180.0, MaxYaw: 180.0, MinPitch: -45.0, MaxPitch: 45.0 } in Casablanca, Havana, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		IAimingConstraintsData AimingConstraints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UndeployTime: 'Float32' in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Default: 3.2 in Casablanca, Havana, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float UndeployTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoDeployInitialDelay: 'Float32' in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Default: 0.2 in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		float AutoDeployInitialDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoDeployGroundDistance: 'Float32' in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Default: 55.0 in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		float AutoDeployGroundDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoDeployMinGroundDistance: 'Float32' in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Default: 20.0 in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		float AutoDeployMinGroundDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimerAttachedToParachuteTransform: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: true in Casablanca.<br/>
		/// </remarks>
		bool AimerAttachedToParachuteTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoDeployEnabled: 'Boolean' in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Default: true in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool AutoDeployEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceAutoDeploy: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool ForceAutoDeploy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoDeployOnceOnSpawnOnly: 'Boolean' in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Default: true in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool AutoDeployOnceOnSpawnOnly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UndeployDelay: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float UndeployDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeployDelay: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float DeployDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsInParachute: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Glacier, Kingston.<br/>
		/// </remarks>
		bool IsInParachute
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeployTime: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 1.85 in Havana.<br/>
		/// </remarks>
		float DeployTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
