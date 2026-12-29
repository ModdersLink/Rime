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
	/// InformationLevelCalculationDataDiscrete, declared in Beyond, Glacier, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier, Morrison.<br/>
	/// </remarks>
	public interface IInformationLevelCalculationDataDiscrete :
		IInformationLevelCalculationData
	{
		/// <remarks>
		/// DiscreteAmount: 'Float32' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: 0.0 in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		float DiscreteAmount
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
