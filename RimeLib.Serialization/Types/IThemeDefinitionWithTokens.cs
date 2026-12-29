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
	/// ThemeDefinitionWithTokens, declared in FC25, FC26, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Glacier.<br/>
	/// </remarks>
	public interface IThemeDefinitionWithTokens :
		IThemeDefinitionBase
	{
		/// <remarks>
		/// ThemeTokens: 'ThemeToken[]' in FC25, FC26, Glacier.<br/>
		/// Flags: none in FC25, FC26, Glacier.<br/>
		/// </remarks>
		IList<IThemeToken?> ThemeTokens
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
