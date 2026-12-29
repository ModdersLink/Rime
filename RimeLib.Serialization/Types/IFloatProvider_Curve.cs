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
	/// FloatProvider_Curve, declared in Beyond, Contact, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3.<br/>
	/// </remarks>
	public interface IFloatProvider_Curve :
		IFloatProvider
	{
		/// <summary>
		/// The type of FloatProvider_Curve.Curve, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatCurve?: 'FloatCurve' from Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3.<br/>
		/// IAudioCurve: 'AudioCurve' from Contact.<br/>
		/// </remarks>
		public union CurveUnion(IFloatCurve?, IAudioCurve);

		/// <remarks>
		/// XValue: 'FloatProvider' in Beyond, Contact, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3.<br/>
		/// Flags: none in Beyond, Contact, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3.<br/>
		/// </remarks>
		IFloatProvider? XValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Curve: 'FloatCurve' in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3, 'AudioCurve' in Contact.<br/>
		/// Flags: none in Beyond, Contact, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3.<br/>
		/// Default: { Points: null, CurveType: 0 } in Contact.<br/>
		/// </remarks>
		CurveUnion Curve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
