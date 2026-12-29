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
	/// CinematicInstanceRuntimeEntityData, declared in FC25, FC26, Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Havana.<br/>
	/// </remarks>
	public interface ICinematicInstanceRuntimeEntityData :
		IEntityData
	{
		/// <remarks>
		/// Instance: 'CinematicInstance' in FC25, FC26, Havana.<br/>
		/// Flags: none in FC25, FC26, Havana.<br/>
		/// </remarks>
		ICinematicInstance? Instance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InstanceHash: 'UInt32' in FC25, FC26, Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Havana, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26, Havana.<br/>
		/// </remarks>
		uint InstanceHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FocusJoint: 'LinearTransform' in Havana.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Havana.<br/>
		/// </remarks>
		ILinearTransform FocusJoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShotList: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0.0 in Havana.<br/>
		/// </remarks>
		float ShotList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExternalTime: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: -1.0 in Havana.<br/>
		/// </remarks>
		float ExternalTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
