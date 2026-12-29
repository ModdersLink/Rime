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
	/// DiceSkeletonPartStateData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IDiceSkeletonPartStateData :
		IDataContainer
	{
		/// <remarks>
		/// PartStates: 'DicePartStateData[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IDicePartStateData?> PartStates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkeletonData: 'DiceSkeletonData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { AttachOffset: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } }, AttachSkeletonId: null, SkeletonID: null, Skeleton: null, AttachBone: null } in Glacier.<br/>
		/// </remarks>
		IDiceSkeletonData SkeletonData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
