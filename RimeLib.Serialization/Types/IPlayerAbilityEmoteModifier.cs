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
	/// PlayerAbilityEmoteModifier, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface IPlayerAbilityEmoteModifier :
		IPlayerAbilityModifier
	{
		/// <remarks>
		/// VOIndex: 'Int32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 0 in Walrus.<br/>
		/// </remarks>
		int VOIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AntEnum: 'WriteEnumerationGameState' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IWriteEnumerationGameState? AntEnum
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
