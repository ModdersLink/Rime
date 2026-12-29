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
	/// OffsetNoOverrideVariableData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// Default of OverrideVariableData.UseOverride: false in Contact.<br/>
	/// </remarks>
	public interface IOffsetNoOverrideVariableData :
		IOffsetOverrideVariableData
	{
		/// <remarks>
		/// Value: 'Vec3' in Contact.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Contact.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Contact.<br/>
		/// </remarks>
		IVec3 Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
