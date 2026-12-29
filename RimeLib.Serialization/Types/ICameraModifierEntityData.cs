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
	/// CameraModifierEntityData, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface ICameraModifierEntityData :
		IEntityData
	{
		/// <remarks>
		/// ModifierData: 'CameraModifierData' in Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Walrus.<br/>
		/// Default: { Camera3PMode: 0, Camera3PSide: 0, CameraSmallSpaceMode: 0, CameraRollMode: 0, CameraRollFactor_1p: 1.0, CameraRollFactor_3p: 1.0, CameraRollFactor_Other: 0.0, CameraRoll: 0.0 } in Walrus.<br/>
		/// </remarks>
		ICameraModifierData ModifierData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
