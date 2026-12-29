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
	/// BlackboardElementSenseEventProximityData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IBlackboardElementSenseEventProximityData :
		IBlackboardElementSenseEventData
	{
		/// <remarks>
		/// SensibleProximity: 'SensibleProximityData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ISensibleProximityData? SensibleProximity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Position: 'Vector3Provider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IVector3Provider? Position
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
