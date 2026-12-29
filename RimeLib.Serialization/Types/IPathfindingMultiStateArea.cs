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
	/// PathfindingMultiStateArea, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond.<br/>
	/// </remarks>
	public interface IPathfindingMultiStateArea
	{
		/// <remarks>
		/// States: 'PathfindingMultiStateInfo[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<IPathfindingMultiStateInfo> States
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VolumeHash: 'UInt32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		uint VolumeHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
