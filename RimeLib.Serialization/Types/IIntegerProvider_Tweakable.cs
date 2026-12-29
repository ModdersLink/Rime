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
	/// IntegerProvider_Tweakable, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IIntegerProvider_Tweakable :
		IIntegerProvider
	{
		/// <remarks>
		/// Tweakable: 'TweakableInt' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { SettingReference: { Item: null }, FallbackValue: 0 } in Glacier.<br/>
		/// </remarks>
		ITweakableInt Tweakable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
