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
	/// DingoCollisionHookCameraControllerData, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IDingoCollisionHookCameraControllerData :
		ICameraControllerData
	{
		/// <remarks>
		/// AnchorPositionOverride: 'DynamicCameraVec3' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { Value: { x: 0.0, y: 0.0, z: 0.0 }, Variable: null } in Dingo, { Value: { X: 0.0, Y: 0.0, Z: 0.0 }, Variable: null } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDynamicCameraVec3 AnchorPositionOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PositionOffset: 'DynamicCameraVec3' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { Value: { x: 0.0, y: 0.0, z: 0.0 }, Variable: null } in Dingo, { Value: { X: 0.0, Y: 0.0, Z: 0.0 }, Variable: null } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDynamicCameraVec3 PositionOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideAnchorPosition: 'DynamicCameraBoolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { Variable: null, Value: false } in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDynamicCameraBoolean OverrideAnchorPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnchorType: 'DelMarAnchorType' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 3 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		DelMarAnchorType AnchorType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PositionOffsetReference: 'DingoHookOffsetSpace' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		DingoHookOffsetSpace PositionOffsetReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
