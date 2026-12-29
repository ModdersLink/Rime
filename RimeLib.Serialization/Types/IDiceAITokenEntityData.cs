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
	/// DiceAITokenEntityData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IDiceAITokenEntityData :
		IEntityData
	{
		/// <remarks>
		/// TokenSettings: 'TokenSettings' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Processor: null, TokenType: null, AssignmentSettings: null } in Glacier.<br/>
		/// </remarks>
		ITokenSettings TokenSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
