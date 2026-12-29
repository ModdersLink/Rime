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
	/// BeyondShakeModeChimeraActionData, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// Default of ChimeraActionData.RequiresTemplate: true in Beyond.<br/>
	/// </remarks>
	public interface IBeyondShakeModeChimeraActionData :
		IShakeModeChimeraActionData
	{
		/// <remarks>
		/// DistanceMultiplierCurve: 'FloatCurve' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IFloatCurve? DistanceMultiplierCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Position: 'PositionChimeraInterfaceData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IPositionChimeraInterfaceData? Position
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
