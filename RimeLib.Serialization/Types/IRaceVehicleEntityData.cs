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
	/// RaceVehicleEntityData, declared in Excalibur, Genesis, Jupiter, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Jupiter, Roboto.<br/>
	/// </remarks>
	public interface IRaceVehicleEntityData :
		IControllableEntityData
	{
		/// <summary>
		/// The type of RaceVehicleEntityData.VehicleBundleHash, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBundleIdHash: 'BundleIdHash' from Excalibur, Genesis, Roboto.<br/>
		/// IBundleHash: 'BundleHash' from Jupiter.<br/>
		/// </remarks>
		public union VehicleBundleHashUnion(IBundleIdHash, IBundleHash);

		/// <remarks>
		/// VoiceOverInfo: 'EntityVoiceOverInfo' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IEntityVoiceOverInfo? VoiceOverInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ControllableType: 'CString' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: "" in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		string ControllableType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NameSid: 'CString' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: "" in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		string NameSid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RichPresenceContext: 'UInt32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 0 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		uint RichPresenceContext
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleBundleHash: 'BundleIdHash' in Excalibur, Genesis, Roboto, 'BundleHash' in Jupiter.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { Hash: 0 } in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		VehicleBundleHashUnion VehicleBundleHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Mesh: 'CompositeMeshAsset' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		ICompositeMeshAsset? Mesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RaceVehicleLongNameId: 'CString' in Genesis, Roboto.<br/>
		/// Flags: LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: "" in Genesis, Roboto.<br/>
		/// </remarks>
		string RaceVehicleLongNameId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RaceVehicleMediumNameId: 'CString' in Genesis, Roboto.<br/>
		/// Flags: LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: "" in Genesis, Roboto.<br/>
		/// </remarks>
		string RaceVehicleMediumNameId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RaceVehicleShortNameId: 'CString' in Genesis, Roboto.<br/>
		/// Flags: LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: "" in Genesis, Roboto.<br/>
		/// </remarks>
		string RaceVehicleShortNameId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScuffColor: 'Vec3' in Jupiter.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Jupiter.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Jupiter.<br/>
		/// </remarks>
		IVec3 ScuffColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CockpitMesh: 'ObjectBlueprint' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// </remarks>
		IObjectBlueprint? CockpitMesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WreckedMesh: 'ObjectBlueprint' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// </remarks>
		IObjectBlueprint? WreckedMesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CamouflageVariation: 'VisualUnlockAsset' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// </remarks>
		IVisualUnlockAsset? CamouflageVariation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxPlayersInVehicle: 'Int32' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: -1 in Jupiter.<br/>
		/// </remarks>
		int MaxPlayersInVehicle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpsideDownAngle: 'Float32' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: 120.0 in Jupiter.<br/>
		/// </remarks>
		float UpsideDownAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FlipCarDelay: 'Float32' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: 2.0 in Jupiter.<br/>
		/// </remarks>
		float FlipCarDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EffectMinimimumImpactSpeed: 'Float32' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: 2.5 in Jupiter.<br/>
		/// </remarks>
		float EffectMinimimumImpactSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AngleOfImpact: 'AngleOfImpactData' in Jupiter.<br/>
		/// Flags: Blittable in Jupiter.<br/>
		/// Default: { Zone12Delimiter: 30.0, Zone23Delimiter: 60.0, Zone1Multiplier: 1.0, Zone2Multiplier: 1.0, Zone3Multiplier: 1.0, Enabled: false } in Jupiter.<br/>
		/// </remarks>
		IAngleOfImpactData AngleOfImpact
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Sound: 'RaceVehicleSoundData' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// </remarks>
		IRaceVehicleSoundData? Sound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RaceVehicleName: 'CString' in Jupiter.<br/>
		/// Flags: LayoutImmutable in Jupiter.<br/>
		/// Default: "" in Jupiter.<br/>
		/// </remarks>
		string RaceVehicleName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RaceVehicleNameId: 'CString' in Jupiter.<br/>
		/// Flags: LayoutImmutable in Jupiter.<br/>
		/// Default: "" in Jupiter.<br/>
		/// </remarks>
		string RaceVehicleNameId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FadeInTime: 'Float32' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: 2.0 in Jupiter.<br/>
		/// </remarks>
		float FadeInTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FadeOutTime: 'Float32' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: 1.0 in Jupiter.<br/>
		/// </remarks>
		float FadeOutTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForegroundRenderCockpitMesh: 'Boolean' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: true in Jupiter.<br/>
		/// </remarks>
		bool ForegroundRenderCockpitMesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
