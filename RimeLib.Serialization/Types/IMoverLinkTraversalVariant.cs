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
	/// MoverLinkTraversalVariant, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond.<br/>
	/// </remarks>
	public interface IMoverLinkTraversalVariant
	{
		/// <remarks>
		/// TraversalProps: 'MoverLinkTraversalProps' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { OrientationParams: { ShortHopBlendCurve: null, OrientToFlyingBlendCurve: null, OrientToLandingBlendCurve: null, OrientToLandingDuration: 0.5, OrientToFlyingDuration: 0.5 }, JumpStageParams: null, SpeedBlendCurve: null, LaunchSpeed: 0.0, MayUseDist: 0.0, PathMode: 0, TraversalSpeed: 0.0, IdealCrossingDist: 0.0, AngledPathBlendDist: 0.25, AlignmentAngleThreshold: 45.0, IsJump: true } in Beyond.<br/>
		/// </remarks>
		IMoverLinkTraversalProps TraversalProps
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LinkUsageFlags: 'UInt32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		uint LinkUsageFlags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchAnyFlags: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: true in Beyond.<br/>
		/// </remarks>
		bool MatchAnyFlags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
