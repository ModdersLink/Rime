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
	/// SignedDistanceFieldDynamicState, declared in Madden25.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Madden25.<br/>
	/// </remarks>
	public interface ISignedDistanceFieldDynamicState
	{
		/// <remarks>
		/// Transform: 'LinearTransform' in Madden25.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Madden25.<br/>
		/// </remarks>
		ILinearTransform Transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QueryResultsFixed: 'SignedDistanceFieldQueryResults' in Madden25.<br/>
		/// Flags: none in Madden25.<br/>
		/// Default: { Hulls: null, Spheres: null, Capsules: null, Boxes: null } in Madden25.<br/>
		/// </remarks>
		ISignedDistanceFieldQueryResults QueryResultsFixed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QueryResultsDynamic: 'SignedDistanceFieldQueryResults' in Madden25.<br/>
		/// Flags: none in Madden25.<br/>
		/// Default: { Hulls: null, Spheres: null, Capsules: null, Boxes: null } in Madden25.<br/>
		/// </remarks>
		ISignedDistanceFieldQueryResults QueryResultsDynamic
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: 0 in Madden25.<br/>
		/// </remarks>
		byte FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
