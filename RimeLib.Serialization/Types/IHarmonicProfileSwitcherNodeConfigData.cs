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
	/// HarmonicProfileSwitcherNodeConfigData, declared in Excalibur, Genesis, Morrison, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Morrison, Roboto.<br/>
	/// </remarks>
	public interface IHarmonicProfileSwitcherNodeConfigData :
		IAudioGraphNodeConfigData
	{
		/// <remarks>
		/// Profiles: 'HarmonicProfile[]' in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// </remarks>
		IList<IHarmonicProfile?> Profiles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
