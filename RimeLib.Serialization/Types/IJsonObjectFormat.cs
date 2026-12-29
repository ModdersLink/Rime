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
	/// JsonObjectFormat, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IJsonObjectFormat :
		IJsonFormat
	{
		/// <remarks>
		/// Elements: 'JsonKeyValuePairFormat[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<IJsonKeyValuePairFormat> Elements
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
