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
	/// MESoldierWeaponsComponentData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IMESoldierWeaponsComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// WeaponsBinding: 'MESoldierWeaponsComponentBinding' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { Zoomed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Recoil: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Mirror: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsFiringEnabled: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponFired: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Contact.<br/>
		/// </remarks>
		IMESoldierWeaponsComponentBinding WeaponsBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponGameStates: 'MESoldierWeaponsGameStates' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { WeaponFired: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Contact.<br/>
		/// </remarks>
		IMESoldierWeaponsGameStates WeaponGameStates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAIAimingAdjustmentAngle: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 10.0 in Contact.<br/>
		/// </remarks>
		float MaxAIAimingAdjustmentAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAIAimingAdjustmentAngleCos: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.0 in Contact.<br/>
		/// </remarks>
		float MaxAIAimingAdjustmentAngleCos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultFiringTransform: 'TransformProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ITransformProvider? DefaultFiringTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasInfiniteAmmo: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasInfiniteAmmo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
