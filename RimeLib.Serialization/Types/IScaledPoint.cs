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
	/// ScaledPoint, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IScaledPoint
	{
		/// <remarks>
		/// Pairs: 'Vector3ScaleRegionPair[]' in Dingo, Dingo_1.0.32.5, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IList<IVector3ScaleRegionPair> Pairs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumPairs: 'Int32' in Dingo, Dingo_1.0.32.5, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier, Madden26, Blittable | LayoutImmutable in Madden25, Morrison.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		int NumPairs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransformChain: 'JointTransform[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<IJointTransform> TransformChain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
