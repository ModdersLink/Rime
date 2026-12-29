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
	/// SenseProximityData, declared in Beyond, Contact, Glacier, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Glacier, Morrison.<br/>
	/// </remarks>
	public interface ISenseProximityData :
		ISenseData
	{
		/// <remarks>
		/// DefaultParameters: 'SenseProximityParametersData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		new ISenseProximityParametersData? DefaultParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlackboardElementEventListeners: 'BlackboardElementQuery[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IBlackboardElementQuery?> BlackboardElementEventListeners
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
