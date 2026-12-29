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
	/// StateSequenceChannelEntityData, declared in Genesis.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis.<br/>
	/// </remarks>
	public interface IStateSequenceChannelEntityData :
		IGameModeChannelEntityData
	{
		/// <remarks>
		/// Sequences: 'SequenceIdPair[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<ISequenceIdPair> Sequences
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
