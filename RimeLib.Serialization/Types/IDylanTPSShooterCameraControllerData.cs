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
	/// DylanTPSShooterCameraControllerData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IDylanTPSShooterCameraControllerData :
		ICustomInputCameraControllerData
	{
		/// <remarks>
		/// IsFrozen: 'DynamicCameraBoolean' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Variable: null, Value: false } in Morrison.<br/>
		/// </remarks>
		IDynamicCameraBoolean IsFrozen
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncorporateWeaponSensitivity: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: true in Morrison.<br/>
		/// </remarks>
		bool IncorporateWeaponSensitivity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
