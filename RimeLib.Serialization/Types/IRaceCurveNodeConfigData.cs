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
	/// RaceCurveNodeConfigData, declared in Excalibur, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Roboto.<br/>
	/// </remarks>
	public interface IRaceCurveNodeConfigData :
		IAudioGraphNodeConfigData
	{
		/// <remarks>
		/// CurvePoints: 'CurveNodePoint[]' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IList<ICurveNodePoint> CurvePoints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
