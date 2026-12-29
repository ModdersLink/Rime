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
	/// FifaBCGameObjectManagerData, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IFifaBCGameObjectManagerData :
		IBCGameObjectManagerData
	{
		/// <remarks>
		/// fifaGameDB: 'FifaGameDB' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IFifaGameDB? fifaGameDB
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// memSizeSSDB: 'PlatformScalableInt' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Default: 32, Ios: 32, Ps5: 32, Nx: 32, Ps4: 32, Xbsx: 32, Linux: 32, Xb1: 32, Android: 32, Osx: 32 } in FC25.<br/>
		/// </remarks>
		IPlatformScalableInt memSizeSSDB
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// memSizeSSDBPenta: 'PlatformScalableInt' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Default: 16, Ios: 16, Ps5: 16, Nx: 16, Ps4: 16, Xbsx: 16, Linux: 16, Xb1: 16, Android: 16, Osx: 16 } in FC25.<br/>
		/// </remarks>
		IPlatformScalableInt memSizeSSDBPenta
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
