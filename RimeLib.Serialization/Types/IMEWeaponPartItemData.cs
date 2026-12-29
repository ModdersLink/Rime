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
	/// MEWeaponPartItemData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// Default of ItemData.ItemType: 3 in Contact.<br/>
	/// </remarks>
	public interface IMEWeaponPartItemData :
		IMEEquipmentItemData
	{
		/// <remarks>
		/// PartType: 'Int32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: -1 in Contact.<br/>
		/// </remarks>
		int PartType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponType: 'MEWeaponType' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		MEWeaponType WeaponType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeldBaseStats: 'BWStatElement[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IBWStatElement> HeldBaseStats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeldStats: 'BWStatAggragationElement[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IBWStatAggragationElement> HeldStats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatusEffectsAppliedWhenHeld: 'BWTimeline[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IBWTimeline?> StatusEffectsAppliedWhenHeld
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReticleUIOverride: 'UIBlueprintSelector' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IUIBlueprintSelector? ReticleUIOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScopeUIOverride: 'UIBlueprintSelector' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IUIBlueprintSelector? ScopeUIOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CustomShaderParameters: 'CustomShaderParameter[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<ICustomShaderParameter> CustomShaderParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomedCameraModeTableTagOverride: 'CameraModeTableTag' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ICameraModeTableTag? ZoomedCameraModeTableTagOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FOVOverride: 'CinebotControllerFOVOverride' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ICinebotControllerFOVOverride? FOVOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
