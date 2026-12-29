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
	/// ProximityControllerData, declared in PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW3.<br/>
	/// </remarks>
	public interface IProximityControllerData :
		ITargetingControllerData
	{
		/// <remarks>
		/// TargetRange: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 5.0 in PVZGW3.<br/>
		/// </remarks>
		float TargetRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetType: 'ProximityControllerTargetType' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 1 in PVZGW3.<br/>
		/// </remarks>
		ProximityControllerTargetType TargetType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaitForEngineCutoff: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool WaitForEngineCutoff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
