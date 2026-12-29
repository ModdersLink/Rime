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
	/// ReactionCollection, declared in Beyond, Dingo, Dingo_1.0.32.5, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Glacier.<br/>
	/// </remarks>
	public interface IReactionCollection :
		IReactionBaseAsset
	{
		/// <remarks>
		/// Reactions: 'ReactionBaseAsset[]' in Beyond, Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IList<IReactionBaseAsset?> Reactions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
