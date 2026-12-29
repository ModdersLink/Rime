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
	/// InformationLevelCalculationDataCurveInfoLevel, declared in Beyond, Glacier, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier, Morrison.<br/>
	/// </remarks>
	public interface IInformationLevelCalculationDataCurveInfoLevel :
		IInformationLevelCalculationData
	{
		/// <remarks>
		/// InformationLevelCurve: 'FloatCurve' in Beyond, Glacier, Morrison.<br/>
		/// Flags: none in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		IFloatCurve? InformationLevelCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Formula: 'CString' in Glacier.<br/>
		/// Flags: Homogeneous in Glacier.<br/>
		/// Default: "" in Glacier.<br/>
		/// </remarks>
		string Formula
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
