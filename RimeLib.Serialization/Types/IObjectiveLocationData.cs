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
	/// ObjectiveLocationData, declared in Beyond, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Beyond, Glacier.<br/>
	/// </remarks>
	public interface IObjectiveLocationData
	{
		/// <remarks>
		/// ObjectivePosition: 'Vec3' in Beyond, Glacier.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Blittable in Glacier.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond, { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier.<br/>
		/// </remarks>
		IVec3 ObjectivePosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObjectiveID: 'UInt32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		uint ObjectiveID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObjectiveId: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		uint ObjectiveId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
