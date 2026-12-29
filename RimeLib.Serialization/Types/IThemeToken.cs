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
	/// ThemeToken, declared in FC25, FC26, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Glacier.<br/>
	/// </remarks>
	public interface IThemeToken :
		IDataContainer
	{
		/// <remarks>
		/// Value: 'BoxedValueRef' in FC25, FC26, Glacier.<br/>
		/// Flags: LayoutImmutable in FC25, none in FC26, Glacier.<br/>
		/// </remarks>
		BoxedValueRef Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KeyHash: 'UInt32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		uint KeyHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Mode: 'TokenMode' in FC26, Glacier.<br/>
		/// Flags: Blittable in FC26, Glacier.<br/>
		/// Default: 0 in FC26, Glacier.<br/>
		/// </remarks>
		TokenMode Mode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TokenDefinition: 'ThemeTokenDefinition' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IThemeTokenDefinition? TokenDefinition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
