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
	/// DiceDampenPositionCameraControllerData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IDiceDampenPositionCameraControllerData :
		ICameraControllerData
	{
		/// <remarks>
		/// PositionCorrection: 'DynamicCameraVec3' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { Value: { X: 0.0, Y: 0.0, Z: 0.0 }, Variable: null } in Glacier, Kingston.<br/>
		/// </remarks>
		IDynamicCameraVec3 PositionCorrection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForwardDampingFactor: 'DynamicCameraFloat' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { Variable: null, Value: 1.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IDynamicCameraFloat ForwardDampingFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LateralDampingFactor: 'DynamicCameraFloat' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { Variable: null, Value: -1.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IDynamicCameraFloat LateralDampingFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VerticalDampingFactor: 'DynamicCameraFloat' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { Variable: null, Value: -1.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IDynamicCameraFloat VerticalDampingFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DampingMultiplier: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 1.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float DampingMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DampingSpace: 'DampingSpace' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		DampingSpace DampingSpace
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
