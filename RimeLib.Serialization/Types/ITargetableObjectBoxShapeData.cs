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
	/// TargetableObjectBoxShapeData, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface ITargetableObjectBoxShapeData :
		ITargetableObjectShapeData
	{
		/// <remarks>
		/// Dimensions: 'Vec3' in Beyond.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in Beyond.<br/>
		/// </remarks>
		IVec3 Dimensions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
