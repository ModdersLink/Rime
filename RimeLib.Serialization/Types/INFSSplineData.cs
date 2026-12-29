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
	/// NFSSplineData, declared in Genesis, Jupiter, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Jupiter, NFS12.<br/>
	/// </remarks>
	public interface INFSSplineData :
		IGameComponentEntityData,
		IGameEntityData
	{
		/// <remarks>
		/// Points: 'NFSSplineControlPointData[]' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: none in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		IList<INFSSplineControlPointData?> Points
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
