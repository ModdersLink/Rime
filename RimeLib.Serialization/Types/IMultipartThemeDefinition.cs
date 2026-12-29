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
	/// MultipartThemeDefinition, declared in FC25, FC26, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Glacier.<br/>
	/// </remarks>
	public interface IMultipartThemeDefinition :
		IThemeDefinitionWithTokens
	{
		/// <summary>
		/// The type of MultipartThemeDefinition.Parts, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IThemeDefinition?&gt;: 'ThemeDefinition[]' from FC26.<br/>
		/// IList&lt;IThemeDefinitionWithTokens?&gt;: 'ThemeDefinitionWithTokens[]' from Glacier.<br/>
		/// </remarks>
		public union PartsUnion(IList<IThemeDefinition?>, IList<IThemeDefinitionWithTokens?>);

		/// <remarks>
		/// Parts: 'ThemeDefinition[]' in FC26, 'ThemeDefinitionWithTokens[]' in Glacier.<br/>
		/// Flags: none in FC26, Glacier.<br/>
		/// </remarks>
		PartsUnion Parts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
