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
	/// ThemeTokenReference, declared in FC25, FC26, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Glacier.<br/>
	/// </remarks>
	public interface IThemeTokenReference :
		IDataContainer
	{
		/// <remarks>
		/// KeyHash: 'UInt32' in FC25, FC26, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26, Glacier.<br/>
		/// Default: 0 in FC25, FC26, Glacier.<br/>
		/// </remarks>
		uint KeyHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
