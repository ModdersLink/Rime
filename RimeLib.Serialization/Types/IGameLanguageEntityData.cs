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
	/// GameLanguageEntityData, declared in Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, PVZGW3, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, PVZGW3, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IGameLanguageEntityData :
		IEntityData
	{
		/// <remarks>
		/// Languages: 'LanguageFormat[]' in Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, PVZGW3, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, PVZGW3, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IList<LanguageFormat> Languages
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
