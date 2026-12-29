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
	/// CurveNodeConfigData, declared in Genesis.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis.<br/>
	/// </remarks>
	public interface ICurveNodeConfigData :
		IAudioGraphNodeConfigData
	{
		/// <remarks>
		/// CurvePoints: 'CurveNodePoint[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<ICurveNodePoint> CurvePoints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
