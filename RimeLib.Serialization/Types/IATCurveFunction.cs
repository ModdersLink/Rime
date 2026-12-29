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
	/// ATCurveFunction, declared in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IATCurveFunction :
		IATFunctionNode
	{
		/// <summary>
		/// The type of ATCurveFunction.Curve, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatCurve?: 'FloatCurve' from Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// IList&lt;IVec3&gt;: 'Vec3[]' from Contact, PVZGW2.<br/>
		/// </remarks>
		public union CurveUnion(IFloatCurve?, IList<IVec3>);

		/// <remarks>
		/// Input: 'ATFloatInput' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IATFloatInput? Input
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Curve: 'FloatCurve' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, 'Vec3[]' in Contact, PVZGW2.<br/>
		/// Flags: none in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		CurveUnion Curve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
