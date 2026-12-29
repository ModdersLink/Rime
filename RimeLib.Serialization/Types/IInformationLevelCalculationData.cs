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
	/// InformationLevelCalculationData, declared in Beyond, Glacier, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier, Morrison.<br/>
	/// </remarks>
	public interface IInformationLevelCalculationData :
		IDataContainer
	{
		/// <remarks>
		/// DistanceModifier: 'FloatCurve' in Beyond, Glacier, Morrison.<br/>
		/// Flags: none in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		IFloatCurve? DistanceModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApplyDeltaTime: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// </remarks>
		bool ApplyDeltaTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
