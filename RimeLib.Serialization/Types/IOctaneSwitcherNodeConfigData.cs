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
	/// OctaneSwitcherNodeConfigData, declared in Casablanca, Contact, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
	/// </remarks>
	public interface IOctaneSwitcherNodeConfigData :
		IAudioGraphNodeConfigData
	{
		/// <remarks>
		/// Assets: 'OctaneAsset[]' in Casablanca, Contact, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// Flags: none in Casablanca, Contact, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// </remarks>
		IList<IOctaneAsset?> Assets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
