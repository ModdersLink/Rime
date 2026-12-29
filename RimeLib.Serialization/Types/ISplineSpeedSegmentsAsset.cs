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
	/// SplineSpeedSegmentsAsset, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Roboto.<br/>
	/// </remarks>
	public interface ISplineSpeedSegmentsAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// SpeedSegments: 'SplineSpeedSegment[]' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		IList<ISplineSpeedSegment?> SpeedSegments
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
