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
	/// NuiSpeechConfiguration, declared in Genesis, Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Jupiter.<br/>
	/// </remarks>
	public interface INuiSpeechConfiguration :
		IAsset
	{
		/// <remarks>
		/// DialectsConfiguration: 'NuiSpeechDialect[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<INuiSpeechDialect?> DialectsConfiguration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultConfidencePolicy: 'NuiSpeechConfidencePolicySetup' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		INuiSpeechConfidencePolicySetup? DefaultConfidencePolicy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CompiledGrammars: 'NuiSpeechCompiledGrammar[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<INuiSpeechCompiledGrammar?> CompiledGrammars
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
