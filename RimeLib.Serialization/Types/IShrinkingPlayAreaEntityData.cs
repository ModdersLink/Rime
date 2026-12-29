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
	/// ShrinkingPlayAreaEntityData, declared in Casablanca, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier.<br/>
	/// </remarks>
	public interface IShrinkingPlayAreaEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of ShrinkingPlayAreaEntityData.ZoneSizeArray, which differs between games.
		/// </summary>
		/// <remarks>
		/// IZoneSizeArray?: 'ZoneSizeArray' from Casablanca.<br/>
		/// IList&lt;float&gt;: 'Float32[]' from Glacier.<br/>
		/// </remarks>
		public union ZoneSizeArrayUnion(IZoneSizeArray?, IList<float>);

		/// <remarks>
		/// StableTime: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 60.0 in Casablanca.<br/>
		/// </remarks>
		float StableTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FixedInitialCentre: 'Vec3' in Casablanca, Glacier.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Blittable in Glacier.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier.<br/>
		/// </remarks>
		IVec3 FixedInitialCentre
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentZoneColor: 'Vec4' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca.<br/>
		/// Default: { x: 1.0, y: 0.4, z: 0.0, w: 1.0 } in Casablanca.<br/>
		/// </remarks>
		IVec4 CurrentZoneColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetZoneColor: 'Vec4' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca.<br/>
		/// Default: { x: 0.2, y: 0.9, z: 1.0, w: 1.0 } in Casablanca.<br/>
		/// </remarks>
		IVec4 TargetZoneColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutOfBoundsPrimaryColor: 'Vec4' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca.<br/>
		/// Default: { x: 0.15, y: 0.15, z: 0.15, w: 0.6 } in Casablanca.<br/>
		/// </remarks>
		IVec4 OutOfBoundsPrimaryColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutOfBoundsSecondaryColor: 'Vec4' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca.<br/>
		/// Default: { x: 0.1, y: 0.1, z: 0.1, w: 0.6 } in Casablanca.<br/>
		/// </remarks>
		IVec4 OutOfBoundsSecondaryColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShrinkTime: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 60.0 in Casablanca.<br/>
		/// </remarks>
		float ShrinkTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoneSizeArray: 'ZoneSizeArray' in Casablanca, 'Float32[]' in Glacier.<br/>
		/// Flags: none in Casablanca, Glacier.<br/>
		/// </remarks>
		ZoneSizeArrayUnion ZoneSizeArray
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoneHeight: 'Float32' in Casablanca, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Blittable in Glacier.<br/>
		/// Default: 100.0 in Casablanca, Glacier.<br/>
		/// </remarks>
		float ZoneHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaterLevel: 'Float32' in Casablanca, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Blittable in Glacier.<br/>
		/// Default: -1000.0 in Casablanca, Glacier.<br/>
		/// </remarks>
		float WaterLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlobalAreaWeightMultiplier: 'Float32' in Casablanca, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Blittable in Glacier.<br/>
		/// Default: 1.0 in Casablanca, Glacier.<br/>
		/// </remarks>
		float GlobalAreaWeightMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SizeIndexForConstrainingCirclesToHardRestrictShape: 'Int32' in Casablanca, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Blittable in Glacier.<br/>
		/// Default: 2 in Casablanca, Glacier.<br/>
		/// </remarks>
		int SizeIndexForConstrainingCirclesToHardRestrictShape
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageAmount: 'Int32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0 in Casablanca.<br/>
		/// </remarks>
		int DamageAmount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageFrequency: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0.0 in Casablanca.<br/>
		/// </remarks>
		float DamageFrequency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreMeshNameHashes: 'UInt32[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<uint> IgnoreMeshNameHashes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SizeIndexForDestruction: 'Int32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 1 in Casablanca.<br/>
		/// </remarks>
		int SizeIndexForDestruction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageMaterial: 'MaterialDecl' in Casablanca.<br/>
		/// Flags: Blittable in Casablanca.<br/>
		/// Default: { Packed: 0 } in Casablanca.<br/>
		/// </remarks>
		IMaterialDecl DamageMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageUnlockAsset: 'UnlockAssetBase' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IUnlockAssetBase? DamageUnlockAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentZoneWidth: 'Int32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 3 in Casablanca.<br/>
		/// </remarks>
		int CurrentZoneWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetZoneWidth: 'Int32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 3 in Casablanca.<br/>
		/// </remarks>
		int TargetZoneWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutOfBoundsPrimaryStripeWidth: 'Int32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 1 in Casablanca.<br/>
		/// </remarks>
		int OutOfBoundsPrimaryStripeWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutOfBoundsSecondaryStripeWidth: 'Int32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 3 in Casablanca.<br/>
		/// </remarks>
		int OutOfBoundsSecondaryStripeWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FinalZoneRadius: 'Float32' in Casablanca, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Blittable in Glacier.<br/>
		/// Default: 0.25 in Casablanca, Glacier.<br/>
		/// </remarks>
		float FinalZoneRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsFinalZoneFixedAtStart: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool IsFinalZoneFixedAtStart
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseCameraPosition: 'Boolean' in Casablanca, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier.<br/>
		/// </remarks>
		bool UseCameraPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DestructionEnabled: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool DestructionEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsFixedInitialCentre: 'Boolean' in Casablanca, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier.<br/>
		/// </remarks>
		bool IsFixedInitialCentre
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsTargetZoneAnnounced: 'Boolean' in Casablanca, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier.<br/>
		/// </remarks>
		bool IsTargetZoneAnnounced
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FixedTargetCentre: 'Vec3' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier.<br/>
		/// </remarks>
		IVec3 FixedTargetCentre
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x898a00c5: 'Float32[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<float> _field_0x898a00c5
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x8d404cb8: 'Float32[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<float> _field_0x8d404cb8
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FixedCentres: 'Vec3[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IVec3> FixedCentres
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xcca82706: 'Float32[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<float> _field_0xcca82706
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SeedOverride: 'Int32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: -1 in Glacier.<br/>
		/// </remarks>
		int SeedOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb526e8fa: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1.0 in Glacier.<br/>
		/// </remarks>
		float _field_0xb526e8fa
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxVelocity: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: -1.0 in Glacier.<br/>
		/// </remarks>
		float MaxVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TorusRadius: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 120.0 in Glacier.<br/>
		/// </remarks>
		float TorusRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x7ea06b4a: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 200 in Glacier.<br/>
		/// </remarks>
		uint _field_0x7ea06b4a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsFixedCentres: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool IsFixedCentres
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsFixedTargetCentre: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool IsFixedTargetCentre
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseSmoothMovement: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool UseSmoothMovement
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TorusStyleDamageZoneEnabled: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool TorusStyleDamageZoneEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x9162506e: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool _field_0x9162506e
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xf3b07234: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool _field_0xf3b07234
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xbf717698: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool _field_0xbf717698
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
