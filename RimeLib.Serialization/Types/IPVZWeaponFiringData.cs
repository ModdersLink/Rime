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
	/// PVZWeaponFiringData, declared in PVZGW1, PVZGW2.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1, PVZGW2.<br/>
	/// </remarks>
	public interface IPVZWeaponFiringData :
		IWeaponFiringData
	{
		/// <remarks>
		/// StopWhenFiredTime: 'Float32' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: 0.0 in PVZGW2.<br/>
		/// </remarks>
		new float StopWhenFiredTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UsePrevWeaponZoomAndFOV: 'Boolean' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: false in PVZGW2.<br/>
		/// </remarks>
		new bool UsePrevWeaponZoomAndFOV
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SetZoomLevelOnChange: 'Boolean' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: false in PVZGW2.<br/>
		/// </remarks>
		bool SetZoomLevelOnChange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
