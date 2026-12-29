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
	/// TransformSyncEntityData, declared in MOHW.
	/// </summary>
	/// <remarks>
	/// Flags: Class in MOHW.<br/>
	/// </remarks>
	public interface ITransformSyncEntityData :
		IEntityData
	{
		/// <remarks>
		/// Client: 'LinearTransform' in MOHW.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		ILinearTransform Client
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
