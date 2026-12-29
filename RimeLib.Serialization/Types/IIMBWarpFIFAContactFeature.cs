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
	/// IMBWarpFIFAContactFeature, declared in FC25.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25.<br/>
	/// </remarks>
	public interface IIMBWarpFIFAContactFeature :
		IIMBWarpFeatureAsset
	{
		/// <remarks>
		/// ContactInfo: 'MBWarpFIFAContactInfo[]' in FC25.<br/>
		/// Flags: none in FC25.<br/>
		/// </remarks>
		IList<IMBWarpFIFAContactInfo> ContactInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimpleIKRange: 'MBWarpSimpleCage[]' in FC25.<br/>
		/// Flags: none in FC25.<br/>
		/// </remarks>
		IList<IMBWarpSimpleCage> SimpleIKRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HoldBallExtentInfo: 'MBWarpFIFAHoldBallExtentInfo' in FC25.<br/>
		/// Flags: Blittable in FC25.<br/>
		/// </remarks>
		IMBWarpFIFAHoldBallExtentInfo HoldBallExtentInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
