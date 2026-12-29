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
	/// qbscramble, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface Iqbscramble :
		IAttribsysDataAsset
	{
		/// <remarks>
		/// min_sacks_in_pocket: 'Int32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25, Madden26.<br/>
		/// </remarks>
		int min_sacks_in_pocket
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackThreat_DistanceToLOS_Curve: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? BackThreat_DistanceToLOS_Curve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DiagonalBackThreat_DistanceToLOS_Curve: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? DiagonalBackThreat_DistanceToLOS_Curve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockerThreatDistance: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 4.0 in Madden26.<br/>
		/// </remarks>
		float BlockerThreatDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockerMinDistThreshold: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 3.3 in Madden26.<br/>
		/// </remarks>
		float BlockerMinDistThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
