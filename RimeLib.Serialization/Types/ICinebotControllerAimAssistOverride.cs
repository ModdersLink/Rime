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
	/// CinebotControllerAimAssistOverride, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface ICinebotControllerAimAssistOverride :
		ICinebotControllerOverride
	{
		/// <remarks>
		/// AimAssists: 'AimAssistData[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IAimAssistData?> AimAssists
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
