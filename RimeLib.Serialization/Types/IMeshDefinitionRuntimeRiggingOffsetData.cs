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
	/// MeshDefinitionRuntimeRiggingOffsetData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Glacier.<br/>
	/// </remarks>
	public interface IMeshDefinitionRuntimeRiggingOffsetData
	{
		/// <remarks>
		/// InverseBindPose: 'LinearTransform' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Glacier.<br/>
		/// </remarks>
		ILinearTransform InverseBindPose
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Local: 'Vec3' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier.<br/>
		/// </remarks>
		IVec3 Local
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Index: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		uint Index
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
