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
	/// UIAudioInterface, declared in Beyond, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IUIAudioInterface :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Events: 'UIAudioInterfaceEventData[]' in Beyond, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Madden26, Morrison.<br/>
		/// </remarks>
		IList<IUIAudioInterfaceEventData> Events
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
