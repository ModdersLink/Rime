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
	/// FloatProvider_Utility, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IFloatProvider_Utility :
		IFloatProvider
	{
		/// <summary>
		/// The type of FloatProvider_Utility.UtilityCurve, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAudioCurve: 'AudioCurve' from PVZGW2.<br/>
		/// IFloatCurve?: 'FloatCurve' from PVZGW3.<br/>
		/// </remarks>
		public union UtilityCurveUnion(IAudioCurve, IFloatCurve?);

		/// <remarks>
		/// UtilityValue: 'FloatProvider' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IFloatProvider? UtilityValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UtilityCurve: 'AudioCurve' in PVZGW2, 'FloatCurve' in PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// Default: { Points: null, CurveType: 0 } in PVZGW2.<br/>
		/// </remarks>
		UtilityCurveUnion UtilityCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
