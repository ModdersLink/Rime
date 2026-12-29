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
	/// NuiSpeechLevelConfiguration, declared in Casablanca, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface INuiSpeechLevelConfiguration :
		IAsset
	{
		/// <remarks>
		/// CompiledGrammars: 'NuiSpeechCompiledGrammar[]' in Casablanca, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<INuiSpeechCompiledGrammar?> CompiledGrammars
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
