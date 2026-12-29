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
	/// VoiceLineIdCollection, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface IVoiceLineIdCollection :
		IDataContainer
	{
		/// <remarks>
		/// VoiceLines: 'VoiceLineIdData[]' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IList<IVoiceLineIdData?> VoiceLines
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
