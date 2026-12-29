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
	/// ParameterizedCreatureEntryProvider, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IParameterizedCreatureEntryProvider :
		ICreatureEntryProviderBase
	{
		/// <remarks>
		/// Parameters: 'PayloadParameters' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { ExcludedTags: null, AllowedTags: null, MandatoryTags: null, CreatureScoreRange: { Max: -1.0, Min: -1.0 } } in Morrison.<br/>
		/// </remarks>
		IPayloadParameters Parameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
