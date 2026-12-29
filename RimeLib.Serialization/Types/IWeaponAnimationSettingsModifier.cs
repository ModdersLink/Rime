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
	/// WeaponAnimationSettingsModifier, declared in Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Kingston.<br/>
	/// </remarks>
	public interface IWeaponAnimationSettingsModifier :
		IWeaponModifierDynamicBase
	{
		/// <remarks>
		/// AnimationSettings: 'WeaponAnimationSettingsData' in Kingston.<br/>
		/// Flags: Blittable in Kingston.<br/>
		/// Default: { ZoomGunswayPositionY: 0.0, WeaponOffsetZ: 0.0, KickbackFactor: 1.0, WeaponLagPivotOffsetX: 0.0, WeaponAnglingRoll: 0.0, ZoomInSpeed: 1.0, ProcWeaponLagAmount: 1.0, _field_0x09fb6415: 0.0, ProcRecoilSettleAmount: 1.0, ZoomOutSpeed: 1.0, _field_0xc04c2265: 0.0, WeaponOffsetX: 0.0, ProcRecoilSettleTime: 1.0, WeaponYaw: 0.0, WeaponOffsetY: 0.0, WepFireAnimatedCameraShakeSpeed: 1.0, ProcRollRecoilKickSight: 1.0, PushbackSpeed: 1.0, WeaponAnglingAmount: 0.0, AltZoomInSpeed: 1.0, ProcVerticalRecoilKick: 1.0, _field_0x29ce1563: 0.26, PushbackFactor: 1.0, ShakeAmount: 1.0, WeaponPitch: 0.0, ZoomGunswayPositionX: 0.0, _field_0xe732f89b: 0.0, ProcRollRecoilKick: 1.0, WepFireAnimatedCameraShakeAmount: 0.0, WeaponLagPivotOffsetY: 0.0, _field_0x4121af89: 0.0, _field_0x29990d58: 0.0, ProcRecoilPivotOffsetZ: 0.0, WeaponLagPivotOffsetZ: 0.0, AltZoomOutSpeed: 1.0, ProcHorizontalRecoilKick: 1.0, GripPoseEnable: false } in Kingston.<br/>
		/// </remarks>
		IWeaponAnimationSettingsData AnimationSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomLevelIndex: 'Int32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: -1 in Kingston.<br/>
		/// </remarks>
		int ZoomLevelIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
