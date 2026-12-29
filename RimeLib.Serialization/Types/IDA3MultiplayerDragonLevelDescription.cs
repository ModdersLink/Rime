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
	/// DA3MultiplayerDragonLevelDescription, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IDA3MultiplayerDragonLevelDescription :
		ILevelDescriptionComponent
	{
		/// <remarks>
		/// DragonVariants: 'DA3MPDragonLevelVariant[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IDA3MPDragonLevelVariant> DragonVariants
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
