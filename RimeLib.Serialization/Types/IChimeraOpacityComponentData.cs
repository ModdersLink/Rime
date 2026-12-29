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
	/// ChimeraOpacityComponentData, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IChimeraOpacityComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// OpacityInterpolator: 'ChimeraInterpolatorData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IChimeraInterpolatorData? OpacityInterpolator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceOpacityCurve: 'FloatCurve' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IFloatCurve? DistanceOpacityCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowIntermediateOpacityState: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool AllowIntermediateOpacityState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
