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
	/// RatingsBasedAccelAsset, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IRatingsBasedAccelAsset :
		IAntAsset
	{
		/// <remarks>
		/// MinCurve: 'PWLCurve64Asset' in Madden25.<br/>
		/// Flags: none in Madden25.<br/>
		/// </remarks>
		IPWLCurve64Asset? MinCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxCurve: 'PWLCurve64Asset' in Madden25.<br/>
		/// Flags: none in Madden25.<br/>
		/// </remarks>
		IPWLCurve64Asset? MaxCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Blend: 'AntAsset' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IAntAsset? Blend
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AccelAdjPercentage: 'Float32' in Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: 0.0 in Madden25.<br/>
		/// </remarks>
		float AccelAdjPercentage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinAccel: 'Float32[]' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IList<float> MinAccel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAccel: 'Float32[]' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IList<float> MaxAccel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinRange: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden26.<br/>
		/// </remarks>
		float MinRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxRange: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden26.<br/>
		/// </remarks>
		float MaxRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
