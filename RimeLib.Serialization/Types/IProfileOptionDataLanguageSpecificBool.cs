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
	/// ProfileOptionDataLanguageSpecificBool, declared in Genesis, Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Jupiter.<br/>
	/// </remarks>
	public interface IProfileOptionDataLanguageSpecificBool :
		IProfileOptionDataBool
	{
		/// <remarks>
		/// Languages: 'LanguageValuePair[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<ILanguageValuePair> Languages
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
